using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using ArtoriaCaster.ArtoriaCasterCode.Powers;

namespace ArtoriaCaster.ArtoriaCasterCode.Cards.Rare;

/// <summary>
/// Around Caliburn («La Estrella de Esperanza que te Abraza») — Habilidad NP 2⚡
/// (mínimo 70 NP, consume TODA la carga): removés tus debuffs; 2 Anti-Purga;
/// 2 Fuerza; 8 Bloqueo. Co-op: aliados remueven debuffs y ganan 1 Fuerza.
/// SOBRECARGA: +1 Anti-Purga por cada 20 sobre el mínimo (tope 5).
/// Mejora: 3 Fuerza; 12 Bloqueo.
/// </summary>
public sealed class AroundCaliburn() : ArtoriaCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self), IArtoriaNpCard, ICommandTyped, INpChargeCard
{
    CommandType ICommandTyped.CommandType => CommandType.Arts;
    public bool IsNoblePhantasm => true;

    public const int ChargeCost = 70;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(8m, ValueProp.Move),
        new DynamicVar("AntiPurge", 2),
        new PowerVar<StrengthPower>("Strength", 2m),
        new DynamicVar("ChargeCost", ChargeCost),
        new DynamicVar("PerTwenty", 1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<AntiPurgePower>(), HoverTipFactory.FromPower<OverchargeBlessingPower>()];

    int INpChargeCard.MinimumCharge => ChargeCost;
    protected override bool IsPlayable => NpCharge.CanPay(Owner.Creature, ChargeCost, this);

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (await NpCharge.TryConsumeForPlay(choiceContext, cardPlay, this) is not int tier) return;
        var extraAp = (tier - ChargeCost) / 20 * DynamicVars["PerTwenty"].IntValue;
        var ap = Math.Min(AntiPurgePower.Max, DynamicVars["AntiPurge"].IntValue + extraAp);

        await RemoveOwnDebuffs(choiceContext);
        await PowerCmd.Apply<AntiPurgePower>(choiceContext, Owner.Creature, ap, Owner.Creature, this);
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, DynamicVars["Strength"].BaseValue, Owner.Creature, this);
        var block = NpLevels.Scale(Owner, DynamicVars.Block.BaseValue);
        await CreatureCmd.GainBlock(Owner.Creature, block, ValueProp.Move, cardPlay);

        // Co-op: aliados remueven debuffs y ganan 1 de Fuerza.
        await ForEachAlly(async ally =>
        {
            await Cleanse.RemoveDebuffs(choiceContext, ally, this);
            await PowerCmd.Apply<StrengthPower>(choiceContext, ally, 1m, Owner.Creature, this);
        });
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4m);
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}
