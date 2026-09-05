using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;

/// <summary>
/// La orden de 驚天動地: llená el medidor pagando Vida imparable. Por debajo de 100: hasta 100, 1 de
/// Vida por cada 10 que falten. Con 100 o más: +100 (máx. 300), 1 de Vida por cada 5 (20). Comprás
/// LLEGAR ANTES a la decisión, nunca más total (acta §5). La Vida pagada no factura en ningún lector:
/// el bit <see cref="OlgaTurnBits.PayingUnstoppable"/> se arma antes del daño y se limpia en finally.
/// No se puede jugar si el pago te mataría.
/// </summary>
public sealed class EarthShatteringCommand() : OlgaCard(0, CardType.Skill, CardRarity.Event, TargetType.Self)
{
    public const int HpPerTenBelow = 1;
    public const int HpPerFiveAbove = 1;
    public const int StepAbove = 100;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Threshold", NpChargePower.ManifestThreshold), new DynamicVar("Step", StepAbove)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    private (int gain, int cost) Quote()
    {
        var creature = Owner.Creature;
        var current = NpCharge.Current(creature);
        if (current < NpChargePower.ManifestThreshold)
        {
            var missing = NpChargePower.ManifestThreshold - current;
            return (missing, (missing + 9) / 10 * HpPerTenBelow);
        }
        var room = Math.Max(0, NpCharge.Max(creature) - current);
        var gain = Math.Min(StepAbove, room);
        return (gain, (gain + 4) / 5 * HpPerFiveAbove);
    }

    protected override bool IsPlayable
    {
        get
        {
            var (gain, cost) = Quote();
            return gain > 0 && Owner.Creature.CurrentHp > cost;
        }
    }

    protected override bool ShouldGlowGoldInternal => IsMutable && IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var creature = Owner.Creature;
        var (gain, cost) = Quote();
        if (gain <= 0 || creature.CurrentHp <= cost) return;

        await FgoCombatState.SetCombat(context, creature, OlgaCombatBits.EarthShatteringUsed, 1, this);
        await FgoCombatState.SetTurn(context, creature, OlgaTurnBits.PayingUnstoppable, 1, this);
        try
        {
            await CreatureCmdCompatibility.Damage(
                context, creature, cost, ValueProp.Unblockable | ValueProp.Unpowered, null, this, cardPlay);
        }
        finally
        {
            await FgoCombatState.SetTurn(context, creature, OlgaTurnBits.PayingUnstoppable, 0, this);
        }
        await NpCharge.Gain(context, creature, gain, this);
    }
}
