using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;

/// <summary>
/// La conversión (天衣無縫): manifestada JUNTO con la carta-NP al cruzar 100 — la elección del acta §2
/// son literalmente dos cartas en la mano. Habilidad, 0⚡, Retener + Agotar; consume TODA la Carga NP
/// (mín. 100) por el mismo embudo que los NP y NO hace daño: abre una ventana de *Autoridad
/// (1 carga por cada 50 consumidos, máx. 5; 1 Decreto por turno durante 5 turnos; re-convertir
/// reemplaza la ventana). Como Protectora se manifiesta <see cref="UltimateUEx"/> (mismo efecto,
/// nombre canónico de la Forma 3).
///
/// **P4 (UI del presupuesto):** la carta imprime lo que compra AHORA — <c>!Charges!</c> Decretos de
/// <c>!Magnitude!</c> — con dos <see cref="MeterPreviewVar"/> que leen el medidor vivo. Se hornean
/// al manifestarse (<see cref="BakeBudget"/>, llamado desde <c>MainFile.ManifestPair</c>) y se
/// refrescan solas en cada preview, así que el número sigue subiendo mientras banca.
/// </summary>
public abstract class ConversionCard() : OlgaCard(0, CardType.Skill, CardRarity.Event, TargetType.Self), INpChargeCard
{
    public const int ChargeCost = NpChargePower.ManifestThreshold;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChargeCost", ChargeCost),
        new MeterPreviewVar("Charges", BudgetCharges, Authority.ChargesFor(ChargeCost)),
        new MeterPreviewVar("Magnitude", BudgetMagnitude, DecreeCard.BaseDamage(ChargeCost))
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [NpHoverTip, HoverTipFactory.FromPower<AuthorityPower>(),
            HoverTipFactory.FromKeyword(OlgaKeywords.Decreto)];
    int INpChargeCard.MinimumCharge => ChargeCost;
    protected override bool IsPlayable => NpCharge.CanPay(Owner.Creature, ChargeCost, this);
    protected override bool ShouldGlowGoldInternal => IsMutable && IsPlayable;

    private static int BudgetCharges(Creature creature) => Authority.ChargesFor(OlgaMeter.PreviewTier(creature));

    private static int BudgetMagnitude(Creature creature) => DecreeCard.BaseDamage(OlgaMeter.PreviewTier(creature));

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        var creature = IsMutable ? Owner?.Creature : null;
        var delivered = creature != null && FgoCombatState.GetTurn(creature, OlgaTurnBits.DecreeDelivered) != 0;
        var delivery = new LocString("cards", Id.Entry + (delivered ? ".deliveryNext" : ".deliveryNow"));
        description.Add("Delivery", delivery.GetFormattedText());
        var pending = creature == null ? 0 : Authority.Of(creature)?.Amount ?? 0;
        var replacement = new LocString("cards", Id.Entry + ".replacement");
        replacement.Add("Pending", pending);
        description.Add("Replacement", pending > 0 ? replacement.GetFormattedText() : "");
        var area = creature?.CombatState != null ? IsGuardian : this is UltimateUEx;
        var effect = new LocString("cards", Id.Entry + (area ? ".decreeArea" : ".decree"));
        var magnitude = creature == null ? DecreeCard.BaseDamage(ChargeCost) : BudgetMagnitude(creature);
        effect.Add("Magnitude", magnitude);
        effect.Add("Half", magnitude / 2);
        effect.Add("Buff", DecreeCard.ReinforcementAmount);
        description.Add("DecreeEffect", effect.GetFormattedText());
    }

    /// <summary>Hornea el presupuesto del momento en que la carta llega a la mano (P4).</summary>
    public void BakeBudget(Creature creature)
    {
        ((MeterPreviewVar)DynamicVars["Charges"]).Bake(creature);
        ((MeterPreviewVar)DynamicVars["Magnitude"]).Bake(creature);
    }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (Owner.Creature.CombatState == null) return;
        if (await NpCharge.TryConsumeForPlay(context, cardPlay, this) is not int tier) return;
        await Authority.Open(context, Owner.Creature, tier, this);
        await OlgaMeter.AfterConsumed(context, Owner.Creature, tier, this);
        await MainFile.ExhaustSister(context, Owner.Creature, this);
    }
}

/// <summary>Perfección Absoluta EX (天衣無縫, H3 de las Formas 1-2).</summary>
public sealed class FlawlessnessEx() : ConversionCard;

/// <summary>Ultimate U EX (アルテミット・Ｕ, H3 de la Forma 3).</summary>
public sealed class UltimateUEx() : ConversionCard;
