using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Character;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Relics;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Visuals;

/// <summary>Presentación por jugador: el estado persistente sigue viviendo en la reliquia.</summary>
internal static class OlgaVisuals
{
    internal const string InitialFramesMeta = "fgo_initial_frames";
    internal const string OlgaFramesPath = MainFile.ResPath + "/character/olga_frames.tres";
    internal const string GuardianFramesPath = MainFile.ResPath + "/character/guardian_frames.tres";
    private const string OlgaIdlePath = MainFile.ResPath + "/character/olga_idle.tres";
    private const string GuardianIdlePath = MainFile.ResPath + "/character/guardian_idle.tres";
    private const string IdleGenerationMeta = "fgo_olga_idle_gen";

    // Pivotes y escala del lienzo Balanced. MainFile registra estos mismos valores en FormVisuals.
    internal const float OlgaSpriteX = 53.928082f;
    internal const float OlgaSpriteY = -231.415525f;
    internal const float OlgaSpriteScale = 1.356488f;
    internal const float GuardianSpriteX = 75.269512f;
    internal const float GuardianSpriteY = -257.814634f;
    internal const float GuardianSpriteScale = 1.449127f;

    // Sólo coordina solicitudes EN VUELO de los dos idles. Cada entrada se retira al completar;
    // no conserva SpriteFrames entre salas ni carga acciones de combate fuera del combate.
    private static readonly Dictionary<string, Task<SpriteFrames?>> IdleLoads = [];

    private static bool IsGuardian(Player player) =>
        player.Relics.OfType<ManaReactorCore>().Any(relic => relic.Transformed);

    internal static void PrepareCombat(Creature creature, NCreature? node)
    {
        if (creature.Player is not { Character: Olga } player
            || node?.Visuals.FindChild("Sprite", recursive: true, owned: false) is not AnimatedSprite2D sprite)
        {
            return;
        }

        // NCreature.Create precede CreateAllyNodes y BeforeCombatStartLate. La reliquia ya contiene
        // Transformed aunque la starter todavía no haya reinstalado GuardianFormPower.
        sprite.SetMeta(InitialFramesMeta, IsGuardian(player) ? GuardianFramesPath : OlgaFramesPath);
    }

    internal static void PrepareIdle(Node root, Player player)
    {
        if (player.Character is not Olga
            || root.FindChild("Sprite", recursive: true, owned: false) is not AnimatedSprite2D sprite
            || Engine.GetMainLoop() is not SceneTree tree)
        {
            return;
        }

        var guardian = IsGuardian(player);
        var generation = sprite.GetMeta(IdleGenerationMeta, 0).AsInt32() + 1;
        sprite.SetMeta(IdleGenerationMeta, generation);
        _ = ApplyIdleAsync(root, sprite, tree, guardian, generation);
    }

    private static async Task ApplyIdleAsync(
        Node root, AnimatedSprite2D sprite, SceneTree tree, bool guardian, int generation)
    {
        using var cancellation = new CancellationTokenSource();
        void Cancel() => cancellation.Cancel();
        root.TreeExiting += Cancel;
        try
        {
            var path = guardian ? GuardianIdlePath : OlgaIdlePath;
            if (!IdleLoads.TryGetValue(path, out var load))
            {
                load = LoadIdleAsync(tree, path);
                IdleLoads.Add(path, load);
            }

            // Salir de la sala cancela esta aplicación. La única solicitud compartida termina en
            // segundo plano para consumir LoadThreadedGet y no dejar el recurso retenido por Godot.
            var frames = await load.WaitAsync(TimeSpan.FromSeconds(20), cancellation.Token);
            if (frames is null || cancellation.IsCancellationRequested
                || !GodotObject.IsInstanceValid(sprite)
                || sprite.GetMeta(IdleGenerationMeta, 0).AsInt32() != generation)
            {
                return;
            }

            var x = guardian ? GuardianSpriteX : OlgaSpriteX;
            var y = guardian ? GuardianSpriteY : OlgaSpriteY;
            var scale = guardian ? GuardianSpriteScale : OlgaSpriteScale;
            // Las tres escenas usan FlipH=true sin otro espejo del AnimatedSprite2D.
            sprite.Position = new Vector2(x, y);
            sprite.Scale = new Vector2(scale, scale);
            sprite.FlipH = true;
            sprite.SpriteFrames = frames;
            sprite.Play("idle");
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // El nodo salió de escena; no aplicar recursos a la sala que ya terminó.
        }
        catch (TimeoutException)
        {
            // La presentación deja de esperar, pero LoadIdleAsync conserva el request hasta
            // drenarlo. Retirarlo aquí dejaría el recurso futuro retenido por el loader de Godot.
            MainFile.Logger.Warn("OlgaVisuals: tiempo de espera agotado para el idle; se conserva el fotograma de arranque");
        }
        catch (Exception exception)
        {
            MainFile.Logger.Error($"OlgaVisuals: no se pudo aplicar el idle: {exception.Message}");
        }
        finally
        {
            if (GodotObject.IsInstanceValid(root)) root.TreeExiting -= Cancel;
        }
    }

    private static async Task<SpriteFrames?> LoadIdleAsync(SceneTree tree, string path)
    {
        try
        {
            // Ceder primero permite registrar el Task compartido aun si el recurso ya estaba listo.
            // También permite que la fogata inserte el nodo recién devuelto por Create en el árbol.
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            var requested = ResourceLoader.LoadThreadedRequest(path, "SpriteFrames", useSubThreads: true);
            var status = ResourceLoader.LoadThreadedGetStatus(path);
            if (requested != Error.Ok && status is not
                (ResourceLoader.ThreadLoadStatus.InProgress or ResourceLoader.ThreadLoadStatus.Loaded))
            {
                MainFile.Logger.Error($"OlgaVisuals: no se pudo solicitar {path}: {requested}");
                return null;
            }

            // No hay referencias a nodos de personaje en esta tarea. Incluso si salen todos los
            // clientes del recurso, completarlo drena el loader y retira la entrada temporal.
            // El timeout pertenece a cada consumidor. Este drainer queda compartido hasta que el
            // request nativo concluya; abandonarlo antes dejaría su resultado retenido en Godot.
            while (GodotObject.IsInstanceValid(tree))
            {
                status = ResourceLoader.LoadThreadedGetStatus(path);
                if (status == ResourceLoader.ThreadLoadStatus.Loaded)
                {
                    var frames = ResourceLoader.LoadThreadedGet(path) as SpriteFrames;
                    if (frames is null) MainFile.Logger.Error($"OlgaVisuals: {path} no es SpriteFrames");
                    return frames;
                }
                if (status is ResourceLoader.ThreadLoadStatus.Failed or ResourceLoader.ThreadLoadStatus.InvalidResource)
                {
                    MainFile.Logger.Error($"OlgaVisuals: falló la carga de {path}: {status}");
                    return null;
                }
                await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            }
            return null;
        }
        catch (Exception exception)
        {
            MainFile.Logger.Error($"OlgaVisuals: falló la carga de {path}: {exception.Message}");
            return null;
        }
        finally
        {
            IdleLoads.Remove(path);
        }
    }
}

[HarmonyPatch(typeof(NCreature), nameof(NCreature.Create))]
internal static class OlgaCombatVisualsPatch
{
    private static void Postfix(Creature entity, NCreature? __result) =>
        OlgaVisuals.PrepareCombat(entity, __result);
}

[HarmonyPatch(typeof(NRestSiteCharacter), nameof(NRestSiteCharacter.Create))]
internal static class OlgaRestVisualsPatch
{
    private static void Postfix(Player player, NRestSiteCharacter __result) =>
        OlgaVisuals.PrepareIdle(__result, player);
}

[HarmonyPatch(typeof(NMerchantRoom), "AfterRoomIsLoaded")]
internal static class OlgaMerchantVisualsPatch
{
    private static void Postfix(NMerchantRoom __instance, List<Player> ____players)
    {
        // El motor reordena _players (local primero) y crea PlayerVisuals en ese mismo orden.
        // Usar la lista del room preserva la identidad de dos Olgas con distintas formas en co-op.
        var visuals = __instance.PlayerVisuals;
        if (visuals.Count != ____players.Count)
            MainFile.Logger.Warn("OlgaVisuals: la cantidad de visuales de tienda no coincide con sus jugadores");
        for (var i = 0; i < Math.Min(visuals.Count, ____players.Count); i++)
            OlgaVisuals.PrepareIdle(visuals[i], ____players[i]);
    }
}
