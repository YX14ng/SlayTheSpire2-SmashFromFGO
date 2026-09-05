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

    public override bool IsAllowed(IRunState runState) =>
        runState.Players.Any(player => player.Character is Olga) && (OlgaProgress.Get()?.HasPoints ?? false);

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        var options = new List<EventOption>();
        var data = OlgaProgress.Get();
        if (data != null)
        {
            foreach (AppendKind kind in Enum.GetValues<AppendKind>())
            {
                if (!OlgaProgress.CanRaise(kind, data)) continue;
                var captured = kind;
                options.Add(new EventOption(this, () => Raise(captured),
                    $"{Id.Entry}.pages.INITIAL.options.RAISE_{kind.ToString().ToUpperInvariant()}"));
            }
        }
        options.Add(new EventOption(this, Decline, $"{Id.Entry}.pages.INITIAL.options.DECLINE"));
        return options;
    }

    private Task Raise(AppendKind kind)
    {
        if (!OlgaProgress.TryRaise(kind))
        {
            SetEventFinished(PageDescription("UNAVAILABLE"));
            return Task.CompletedTask;
        }
        var mask = OlgaProgress.CurrentMask();
        Player owner = Owner ?? throw new InvalidOperationException("Directorate Report has no owner.");
        foreach (var relic in owner.Relics)
        {
            if (relic is ManaReactorCore core) core.AppendMask = mask;
        }
        SetEventFinished(PageDescription("APPLIED"));
        return Task.CompletedTask;
    }

    private Task Decline()
    {
        SetEventFinished(PageDescription("DECLINED"));
        return Task.CompletedTask;
    }
}
