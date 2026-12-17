using FGOCore.FGOCoreCode.Visuals;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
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
/// Protectora: después del daño, +2 Fuerza temporal y +1 Energía el próximo turno a cada jugador.
/// Lee la forma al resolver: una NP retenida antes de la transformación también recibe el apoyo,
/// sin agregar una tercera carta ni cambiar el ID persistente de la pareja NP/Autoridad.
/// </summary>
public sealed class PlanetOlgaMarieUnleashed() : OlgaCard(
    0, CardType.Attack, CardRarity.Event, TargetType.AllEnemies), ICommandTyped, INpChargeCard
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
        new NpDamagePreviewVar("NpDamage", maximum: false),
        new NpDamagePreviewVar("NpDamageMax", maximum: true),
        new DynamicVar("Hits", Hits),
        new DynamicVar("ManBonus", 3),
        new DynamicVar("ChargeCost", ChargeCost),
        new PowerVar<CommandBusterStrengthPower>("TeamStrength", 2),
        new PowerVar<EnergyNextTurnPower>("TeamEnergy", 1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        NpHoverTip,
        DamageHoverTip,
        HoverTipFactory.FromPower<CommandBusterStrengthPower>(),
        HoverTipFactory.FromPower<EnergyNextTurnPower>(),
        HoverTipFactory.FromKeyword(OlgaKeywords.AtributoHumano),
        HoverTipFactory.FromKeyword(OlgaKeywords.AtributoEstrella)
    ];
    int INpChargeCard.MinimumCharge => ChargeCost;
    protected override bool IsPlayable => NpCharge.CanPay(Owner.Creature, ChargeCost, this);
    protected override bool ShouldGlowGoldInternal => IsMutable && IsPlayable;

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        var damage = new LocString("cards", Id.Entry + (DynamicVars["NpDamage"].PreviewValue ==
            DynamicVars["NpDamageMax"].PreviewValue ? ".damageSingle" : ".damageRange"));
        DynamicVars.AddTo(damage);
        description.Add("DamageText", damage.GetFormattedText());
        var support = new LocString("cards", Id.Entry + ".guardian");
        support.Add("Strength", DynamicVars["TeamStrength"].IntValue);
        support.Add("Energy", DynamicVars["TeamEnergy"].IntValue);
        description.Add("GuardianEffect", IsGuardian || !IsMutable || Owner?.Creature.CombatState == null
            ? support.GetFormattedText() : "");
    }

    private decimal RawPerHit(int tier)
    {
        var level = IsMutable && Owner != null
            ? Math.Clamp(NpLevels.Get(Owner), 1, NpLevels.MaxLevel(Owner)) : 1;
        return DynamicVars["Base"].BaseValue + PerLevel * level
            + Math.Max(0, tier - ChargeCost) / 100;
    }

    private decimal Forecast(Creature? target, CardPreviewMode mode, bool runGlobalHooks)
    {
        var creature = IsMutable ? Owner?.Creature : null;
        var tier = creature == null ? ChargeCost : OlgaMeter.PreviewTier(creature);
        var bonus = target == null ? 0m
            : FgoAttributes.Is(target, FgoAttribute.Man) ? DynamicVars["ManBonus"].BaseValue
            : FgoAttributes.Is(target, FgoAttribute.Star) ? StarBonus : 0m;
        // El atributo se suma ANTES de Débil/Vulnerable y los demás modificadores, como al resolver.
        var damage = new DamageVar(RawPerHit(tier) + bonus, ValueProp.Move);
        damage.UpdateCardPreview(this, mode, target, runGlobalHooks && creature != null);
        return Math.Floor(Math.Max(0m, damage.PreviewValue));
    }

    private IEnumerable<Creature> ForecastTargets => IsMutable && CombatState is { } state
        ? state.HittableEnemies.Where(enemy => !enemy.IsDead) : [];

    private IHoverTip DamageHoverTip
    {
        get
        {
            var text = new LocString("cards", Id.Entry + ".damageDetail");
            text.Add("Base", DynamicVars["Base"].IntValue);
            text.Add("Level", IsMutable && Owner != null
                ? Math.Clamp(NpLevels.Get(Owner), 1, NpLevels.MaxLevel(Owner)) : 1);
            var creature = IsMutable ? Owner?.Creature : null;
            text.Add("Overcharge", creature == null ? 0
                : Math.Max(0, OlgaMeter.PreviewTier(creature) - ChargeCost) / 100);
            text.Add("Man", DynamicVars["ManBonus"].IntValue);
            var targets = ForecastTargets.Select(target =>
            {
                var line = new LocString("cards", Id.Entry + ".damageTarget");
                line.Add("Target", target.Name);
                line.Add("Damage", Forecast(target, CardPreviewMode.Normal, runGlobalHooks: true));
                line.Add("Hits", Hits);
                return line.GetFormattedText();
            }).ToList();
            text.Add("Targets", targets.Count == 0 ? "" : "\n" + string.Join("\n", targets));
            return new HoverTip(new LocString("cards", Id.Entry + ".damageTitle"), text);
        }
    }

    private sealed class NpDamagePreviewVar(string name, bool maximum) : DynamicVar(name, 7m)
    {
        public override void UpdateCardPreview(
            CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
        {
            var np = (PlanetOlgaMarieUnleashed)card;
            if (target != null)
            {
                PreviewValue = np.Forecast(target, previewMode, runGlobalHooks);
                return;
            }
            // AOEs pueden tener importes distintos por objetivo. El rango evita presentar como
            // universal el valor contra un enemigo sin atributo ni debuff. Reducir en una pasada
            // evita dos listas por variable; los hooks de preview siguen corriendo por objetivo.
            var found = false;
            var extreme = 0m;
            foreach (var enemy in np.ForecastTargets)
            {
                var value = np.Forecast(enemy, previewMode, runGlobalHooks);
                extreme = !found ? value : maximum ? Math.Max(extreme, value) : Math.Min(extreme, value);
                found = true;
            }
            PreviewValue = found ? extreme : np.Forecast(null, previewMode, runGlobalHooks);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var state = Owner.Creature.CombatState;
        if (state == null)
        {
            CommandBonusPower.CancelBonusForPlay(cardPlay);
            return;
        }
        var guardian = IsGuardian;
        if (await NpCharge.TryConsumeForPlay(context, cardPlay, this) is not int tier) return;
        var cinematic = guardian
            ? "/cinematics/planet_olga_marie_guardian.ogv" : "/cinematics/planet_olga_marie.ogv";
        await NpCinematics.BeforeImpact(cardPlay.Player, MainFile.ResPath + cinematic);
        var perHit = RawPerHit(tier);

        var targets = state.HittableEnemies;
        for (var hit = 0; hit < Hits; hit++)
        {
            foreach (var target in targets)
            {
                if (target.IsDead) continue;
                var bonus = FgoAttributes.Is(target, FgoAttribute.Man) ? DynamicVars["ManBonus"].BaseValue
                    : FgoAttributes.Is(target, FgoAttribute.Star) ? StarBonus : 0m;
                VfxCmdCompatibility.PlayOnCreatureCenter(target, "vfx/vfx_starry_impact");
                await CreatureCmdCompatibility.Damage(
                    context, target, perHit + bonus, ValueProp.Move, Owner.Creature, this, cardPlay);
            }
        }
        if (guardian)
        {
            foreach (var ally in state.GetTeammatesOf(Owner.Creature)
                         .Where(ally => ally is { IsDead: false, IsPlayer: true }).ToList())
            {
                // Después de los cinco impactos: el NP no se potencia a sí mismo. Energía
                // diferida por jugador; no depende del orden en que jueguen los compañeros.
                await PowerCmd.Apply<CommandBusterStrengthPower>(
                    context, ally, DynamicVars["TeamStrength"].BaseValue, Owner.Creature, this);
                await PowerCmd.Apply<EnergyNextTurnPower>(
                    context, ally, DynamicVars["TeamEnergy"].BaseValue, Owner.Creature, this);
            }
        }
        await OlgaMeter.AfterConsumed(context, Owner.Creature, tier, this);
        await MainFile.ExhaustSister(context, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Base"].UpgradeValueBy(2m);
        // El compendio no ejecuta previews dinámicos sin una run: conservar también su base.
        DynamicVars["NpDamage"].UpgradeValueBy(2m);
        DynamicVars["NpDamageMax"].UpgradeValueBy(2m);
        DynamicVars["ManBonus"].UpgradeValueBy(2m);
    }
}
