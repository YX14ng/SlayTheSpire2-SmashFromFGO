using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;

namespace FGOCore.FGOCoreCode.Visuals;

public static class NpCinematics
{
    private const string OverlayPath = MainFile.ResPath + "/cinematics/np_cinematic.tscn";
    private static readonly StringName SfxBus = "SFX";
    private static ulong _roomId;
    private static Task<bool> _lastPresentation = Task.FromResult(false);

    /// <summary>Whether this client should show the cinematic for a Noble Phantasm played by
    /// <paramref name="actor"/>. Check before loading video or audio resources.</summary>
    public static bool ShouldPlayFor(Player actor)
    {
        var mode = FgoVisualConfig.NpCinematics;
        if (mode == NpCinematicMode.Disabled) return false;

        return RunManager.Instance.NetService?.Type switch
        {
            NetGameType.Singleplayer => true,
            NetGameType.Host or NetGameType.Client => mode == NpCinematicMode.All || LocalContext.IsMe(actor),
            _ => false,
        };
    }

    /// <summary>Shows the character's own movie once when its manifested NP resolves.
    /// Only solo combat waits. A true result means the cut reached its impact frame.</summary>
    public static Task<bool> BeforeImpact(Player actor, string moviePath)
    {
        var room = NCombatRoom.Instance;
        if (room == null || !CanShow(room, actor)) return Task.FromResult(false);

        bool solo = RunManager.Instance.NetService.Type == NetGameType.Singleplayer;
        var roomId = room.GetInstanceId();
        var previous = _roomId == roomId ? _lastPresentation : Task.FromResult(false);
        if (solo && !previous.IsCompleted) return Task.FromResult(false);
        _roomId = roomId;
        _lastPresentation = PlayAfter(previous, room, actor, moviePath);
        return solo ? _lastPresentation : Task.FromResult(false);
    }

    private static bool CanShow(NCombatRoom room, Player actor) =>
        !NonInteractiveMode.IsActive && GodotObject.IsInstanceValid(room) && room.IsInsideTree() &&
        !room.IsQueuedForDeletion() && NCombatRoom.Instance == room && ShouldPlayFor(actor) &&
        SaveManager.Instance.PrefsSave.FastMode != FastModeType.Instant;

    private static async Task<bool> PlayAfter(Task<bool> previous, NCombatRoom room, Player actor, string moviePath)
    {
        CanvasLayer? overlay = null;
        try
        {
            // A second player's NP can resolve while the first movie is on this client's screen.
            await previous;
            if (!CanShow(room, actor)) return false;
            var tree = room.GetTree();
            var assets = await Task.WhenAll(
                LoadResource(tree, OverlayPath, "PackedScene"),
                LoadResource(tree, moviePath, "VideoStream")).WaitAsync(TimeSpan.FromSeconds(2));
            if (assets[0] is not PackedScene scene || assets[1] is not VideoStream movie ||
                !CanShow(room, actor)) return false;

            overlay = scene.Instantiate<CanvasLayer>();
            if (!overlay.HasSignal("closed")) return false;
            var video = overlay.GetNode<VideoStreamPlayer>("Background/Frame/Video");
            video.Bus = SfxBus;
            video.Stream = movie;
            var finished = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            overlay.Connect("closed", Callable.From<bool>(reachedImpact => finished.TrySetResult(reachedImpact)));
            overlay.TreeExiting += () => finished.TrySetResult(false);
            room.AddChild(overlay);
            return await finished.Task;
        }
        catch (Exception error)
        {
            MainFile.Logger.Warn($"NP cinematic unavailable ({moviePath}): {error.Message}");
            return false;
        }
        finally
        {
            if (GodotObject.IsInstanceValid(overlay) && !overlay!.IsQueuedForDeletion()) overlay.QueueFree();
        }
    }

    private static async Task<Resource?> LoadResource(SceneTree tree, string path, string type)
    {
        if (ResourceLoader.LoadThreadedRequest(path, type) != Error.Ok) return null;
        var status = ResourceLoader.LoadThreadedGetStatus(path);
        while (status == ResourceLoader.ThreadLoadStatus.InProgress)
        {
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            status = ResourceLoader.LoadThreadedGetStatus(path);
        }
        return status == ResourceLoader.ThreadLoadStatus.Loaded ? ResourceLoader.LoadThreadedGet(path) : null;
    }
}
