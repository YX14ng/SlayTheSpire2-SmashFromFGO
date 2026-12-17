using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Runs;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Character;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Meta;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Relics;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Events;

/// <summary>
/// El Informe de la Dirección — evento del Acto 1 (pool de eventos, precedente HolyGrailRitual de
/// FGOCore) donde se gastan los puntos de 追加技能 acumulados: desbloquear (nivel bajo) o subir (nivel
/// alto). Sólo aparece si algún jugador es U-Olga y el perfil tiene puntos. La elección se refleja de
/// inmediato en la starter (estado de run) para que el co-op vea un estado determinista.
/// </summary>
public sealed class DirectorateReport : CustomEventModel
{
    public override ActModel[] Acts => [ModelDb.Act<Overgrowth>()];

    /// <summary>
    /// El pool y las opciones leen sólo estado sincronizado de la run. Cada cliente construye
    /// una instancia por jugador; el índice elegido debe nombrar el mismo append en todos.
    /// </summary>
    public override bool IsAllowed(IRunState runState) =>
        runState.Players.Any(player => player.Character is Olga && player.Relics
            .OfType<ManaReactorCore>().Any(core => core.AppendSnapshot.IsAvailable && core.AppendSnapshot.HasPoints));

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        var options = new List<EventOption>();
        if (Owner?.Relics.OfType<ManaReactorCore>().FirstOrDefault() is { } core)
        {
            foreach (AppendKind kind in Enum.GetValues<AppendKind>())
            {
                if (!core.AppendSnapshot.CanRaise(kind)) continue;
                var captured = kind;
                options.Add(new EventOption(this, () => Raise(captured),
                    $"{Id.Entry}.pages.INITIAL.options.RAISE_{kind.ToString().ToUpperInvariant()}"));
            }
        }
        options.Add(new EventOption(this, Decline, $"{Id.Entry}.pages.INITIAL.options.DECLINE"));
        return options;
    }

    private async Task Raise(AppendKind kind)
    {
        Player owner = Owner ?? throw new InvalidOperationException("Directorate Report has no owner.");
        // Sin Reactor no hay dónde materializar la máscara: se termina SIN gastar el punto del
        // perfil (antes se gastaba igual y la elección no llegaba a la run).
        var cores = owner.Relics.OfType<ManaReactorCore>().ToList();
        if (cores.Count == 0 || !cores[0].AppendSnapshot.CanRaise(kind))
        {
            SetEventFinished(PageDescription("UNAVAILABLE"));
            return;
        }
        var snapshot = await OlgaAppendSync.Exchange(owner, () => OlgaProgress.TryRaise(kind)
            ? OlgaAppendSnapshot.ReadProfile() : OlgaAppendSnapshot.Unavailable);
        if (!snapshot.IsAvailable)
        {
            SetEventFinished(PageDescription("UNAVAILABLE"));
            return;
        }
        foreach (var core in cores) core.ApplyAppendSnapshot(snapshot);
        SetEventFinished(PageDescription("APPLIED"));
    }

    private Task Decline()
    {
        SetEventFinished(PageDescription("DECLINED"));
        return Task.CompletedTask;
    }
}
