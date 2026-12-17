using MashShielder.MashShielderCode.Extensions;
using MashShielder.MashShielderCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace MashShielder.MashShielderCode.Cards.Common;

/// <summary>
/// Mantenimiento del Ortinax — sacrifica el muro para financiar el turno; Agotar
/// limita la recuperación de Energía. El Bloqueo consumido también carga NP, hasta 30.
/// </summary>
public sealed class OrtinaxMaintenance() : MashShielderCard(0, CardType.Skill, CardRarity.Common, TargetType.Self), Cards.IDischargeCard, INpDependentCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("MaxCharge", 30),
        new EnergyVar(1),
        new DynamicVar("BlockThreshold", 10),
        new EnergyVar("BonusEnergy", 0)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(MashKeywords.Descargar), HoverTipFactory.FromPower<NpChargePower>()];

    protected override bool IsPlayable => IsMutable && Owner?.Creature.Block > 0;
    protected override bool ShouldGlowGoldInternal =>
        IsPlayable && (!IsUpgraded || Owner.Creature.Block >= DynamicVars["BlockThreshold"].IntValue);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Creature.Block <= 0) return;

        var block = await Owner.Creature.ConsumeAllBlock(choiceContext, Owner.Creature);
        var energy = DynamicVars.Energy.IntValue;
        if (block >= DynamicVars["BlockThreshold"].IntValue)
            energy += DynamicVars["BonusEnergy"].IntValue;
        await PlayerCmd.GainEnergy(energy, Owner);
        await NpCharge.Gain(choiceContext, Owner.Creature, Math.Min(block, DynamicVars["MaxCharge"].IntValue), this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["BonusEnergy"].UpgradeValueBy(1m);
    }
}
