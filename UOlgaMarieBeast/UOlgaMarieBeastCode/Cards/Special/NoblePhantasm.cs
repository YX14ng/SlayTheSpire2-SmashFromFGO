using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;

/// <summary>
/// Planet Olga Marie: Desatado (すでに過ぎし人理の終／プラネット・オルガマリー) — la carta-NP manifestada
/// al cruzar 100. Buster, área, 5 impactos a TODOS. Por impacto = !Base! + 2·Lv + 1 por cada 100 de
/// Carga sobre el mínimo; contra *atributo *Humano (salas comunes) +!ManBonus! aditivo por impacto —
/// el special real, nadie más del roster premia limpiar el pasto (acta §5); contra *atributo
/// *Estrella +1 (huevo de pascua). Desatado+ (mejora): base 5→7, Humano +3→+5. Fórmula dictada por
/// el juez de balance (parche 12): NADA multiplicativo. 0⚡, Retener + Agotar, consume TODO el medidor.
/// </summary>
public sealed class PlanetOlgaMarieUnleashed() : OlgaCard(
    0, CardType.Attack, CardRarity.Event, TargetType.AllEnemies), ICommandTyped
{
    public const int ChargeCost = NpChargePower.ManifestThreshold;
    public const int Hits = 5;
    public const int PerLevel = 2;
    public const int StarBonus = 1;

    CommandType ICommandTyped.CommandType => CommandType.Buster;
    public bool IsNoblePhantasm => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar("Base", 5m, ValueProp.Move),
        new DynamicVar("Hits", Hits),
        new DynamicVar("ManBonus", 3),
        new DynamicVar("ChargeCost", ChargeCost)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];
    protected override bool IsPlayable => NpCharge.CanPay(Owner.Creature, ChargeCost, this);
    protected override bool ShouldGlowGoldInternal => IsMutable && IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var state = Owner.Creature.CombatState;
        if (state == null) return;
        var tier = await NpCharge.ConsumeAllForNpCard(context, Owner.Creature, ChargeCost, this);
        var level = Math.Clamp(NpLevels.Get(Owner), 1, NpLevels.MaxLevel(Owner));
        var overcharge = Math.Max(0, tier - ChargeCost) / 100;
        var perHit = DynamicVars["Base"].BaseValue + PerLevel * level + overcharge;

        var targets = state.HittableEnemies.Where(enemy => !enemy.IsDead).ToList();
        for (var hit = 0; hit < Hits; hit++)
        {
            foreach (var target in targets)
            {
                if (target.IsDead) continue;
                var bonus = FgoAttributes.Is(target, FgoAttribute.Man) ? DynamicVars["ManBonus"].BaseValue
                    : FgoAttributes.Is(target, FgoAttribute.Star) ? StarBonus : 0m;
                VfxCmd.PlayOnCreatureCenter(target, "vfx/vfx_starry_impact");
                await CreatureCmdCompatibility.Damage(
                    context, target, perHit + bonus, ValueProp.Move, Owner.Creature, this, cardPlay);
            }
        }
        await OlgaMeter.AfterConsumed(context, Owner.Creature, tier, this);
        await MainFile.ExhaustSister(context, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Base"].UpgradeValueBy(2m);
        DynamicVars["ManBonus"].UpgradeValueBy(2m);
    }
}
