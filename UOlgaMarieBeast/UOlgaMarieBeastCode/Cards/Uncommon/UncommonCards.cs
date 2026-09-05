using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;
using HealBlockApi = FGOCore.FGOCoreCode.HealBlock.HealBlock;
using HealBlockPower = FGOCore.FGOCoreCode.HealBlock.HealBlockPower;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Uncommon;

// -------------------------------------------------------------------------------------------------
// Poco comunes (§12.2, 28 cartas). Cinco Poderes viven en Powers/UncommonPowers.cs; el resto resuelve
// entero en OnPlay. Convenciones del mod: los Ataques son OlgaCommandCard (Buster/Arts/Quick, para que
// CommandBonusPower los vea), el daño va por DamageCmd.Attack(...).FromCardFgoCompatibility(...) y los
// recursos por NpCharge.Gain / CritStars.Gain.
// -------------------------------------------------------------------------------------------------

/// <summary>
/// Desdén Absoluto (#1) — Poder *Mal: al final de tu turno, +!PerExposure! de Carga NP por cada
/// punto del contador de *Expuesta, con tope !NpCharge! (P3: lectura por contador, no por presencia).
/// El tope va como <c>Amount</c> del Poder (parche 35) y el por-proc se hornea después de aplicarlo.
/// </summary>
public sealed class UtterDisdain() : OlgaCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<UtterDisdainPower>("NpCharge", 30m),
        new DynamicVar("PerExposure", UtterDisdainPower.NpPerExposure)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<ExposedPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<UtterDisdainPower>(
            context, Owner.Creature, DynamicVars["NpCharge"].BaseValue, Owner.Creature, this);
        if (Owner.Creature.GetPower<UtterDisdainPower>() is { } power)
            power.PerExposure = DynamicVars["PerExposure"].IntValue;
    }

    protected override void OnUpgrade()
    {
        DynamicVars["NpCharge"].UpgradeValueBy(10m);
        DynamicVars["PerExposure"].UpgradeValueBy(10m);
    }
}

/// <summary>¡Nuevo Récord! (#2) — Poder *Mal: al inicio de tu turno, con 50+ estrellas en el banco, +NP.</summary>
public sealed class NewRecord() : OlgaCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<NewRecordPower>("NpCharge", 20m),
        new DynamicVar("Threshold", NewRecordPower.StarThreshold)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        PowerCmd.Apply<NewRecordPower>(
            context, Owner.Creature, DynamicVars["NpCharge"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars["NpCharge"].UpgradeValueBy(10m);
}

/// <summary>Manipulación Estelar (#3) — Poder: +10 NP por turno; mejorada, además +10★.</summary>
public sealed class StellarManipulation() : OlgaCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    private const int UpgradeStars = 10;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StellarManipulationPower>("NpCharge", 10m),
        new DynamicVar("Stars", UpgradeStars)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StellarManipulationPower>(
            context, Owner.Creature, DynamicVars["NpCharge"].BaseValue, Owner.Creature, this);
        // El rider de estrellas vive en el power (patrón DelegatedAuthority): acumula si se repite.
        if (IsUpgraded && Owner.Creature.GetPower<StellarManipulationPower>() is { } power)
            power.Stars += UpgradeStars;
    }

    // La mejora sólo agrega el rider de estrellas (texto +…+ de SimpleLoc).
    protected override void OnUpgrade() { }
}

/// <summary>Protocolo de Emergencia (#4) — Poder: la primera pérdida de Vida de cada turno da Bloqueo.</summary>
public sealed class EmergencyProtocol() : OlgaCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<EmergencyProtocolPower>("Block", 3m)];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        PowerCmd.Apply<EmergencyProtocolPower>(
            context, Owner.Creature, DynamicVars["Block"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars["Block"].UpgradeValueBy(2m);
}

/// <summary>Zona de Exclusión (#5) — Poder: los Ataques que te anulan del todo dan estrellas (máx. 2/turno).</summary>
public sealed class ExclusionZone() : OlgaCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ExclusionZonePower>("Stars", 10m),
        new DynamicVar("Max", ExclusionZonePower.MaxProcsPerTurn)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CritStarsPower>()];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        PowerCmd.Apply<ExclusionZonePower>(
            context, Owner.Creature, DynamicVars["Stars"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars["Stars"].UpgradeValueBy(10m);
}

/// <summary>Cañón Presidencial (#6) — Buster de área: daño a todos y Carga NP.</summary>
public sealed class PresidentCannon() : OlgaCommandCard(
    2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies, CommandType.Buster)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(9m, ValueProp.Move), new DynamicVar("NpCharge", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var state = Owner.Creature.CombatState;
        if (state == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).TargetingAllOpponents(state)
            .WithHitFx("vfx/vfx_attack_blunt").SpawningHitVfxOnEachCreature().Execute(context);
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["NpCharge"].UpgradeValueBy(10m);
    }
}

/// <summary>Doble Sanción (#7) — Arts de dos impactos (anti-Buffer) con Carga NP.</summary>
public sealed class DoubleSanction() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy, CommandType.Arts)
{
    private const int HitCount = 2;

    public override int DamagePortions => HitCount;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(5m, ValueProp.Move),
        new DynamicVar("Hits", HitCount),
        new DynamicVar("NpCharge", 20)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(HitCount)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .OnlyPlayAnimOnce().WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["NpCharge"].UpgradeValueBy(10m);
    }
}

/// <summary>Llamarada Solar (#8) — Buster gordo con rider contra *Amenaza.</summary>
public sealed class FlareBurst() : OlgaCommandCard(
    2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy, CommandType.Buster)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(18m, ValueProp.Move), new DynamicVar("Bonus", 6)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ThreatToHumanityPower>()];
    protected override bool ShouldGlowGoldInternal => ThreatPresent;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var bonus = IsThreat(cardPlay.Target) ? DynamicVars["Bonus"].BaseValue : 0m;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_fire_burst").Execute(context);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6m);
        DynamicVars["Bonus"].UpgradeValueBy(4m);
    }
}

/// <summary>Marine Judgment (#9) — Arts que premia BANCAR el medidor: con 100+ de Carga, estrellas (no la gasta).</summary>
public sealed class MarineJudgment() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy, CommandType.Arts)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new DynamicVar("Stars", 20),
        new DynamicVar("Threshold", NpChargePower.ManifestThreshold)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<CritStarsPower>()];
    protected override bool ShouldGlowGoldInternal =>
        IsMutable && Owner?.Creature != null &&
        NpCharge.Current(Owner.Creature) >= NpChargePower.ManifestThreshold;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // Se lee ANTES de pegar: nada de esta carta toca el medidor, sólo lo mira.
        var banked = NpCharge.Current(Owner.Creature) >= NpChargePower.ManifestThreshold;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (banked) await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["Stars"].UpgradeValueBy(10m);
    }
}

/// <summary>Nacionalización (#10) — Buster barato: contra *Amenaza cobra Carga NP y estrellas.</summary>
public sealed class Nationalization() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy, CommandType.Buster)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new DynamicVar("NpCharge", 10),
        new DynamicVar("Stars", 10)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ThreatToHumanityPower>(),
        HoverTipFactory.FromPower<NpChargePower>()
    ];
    protected override bool ShouldGlowGoldInternal => ThreatPresent;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var threat = IsThreat(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt").Execute(context);
        if (!threat) return;
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

/// <summary>Redistribución Total (#11) — Carga NP a secas; si estás *Expuesta, mucha más.</summary>
public sealed class TotalRedistribution() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    // P3: el bono ya no es un salto binario («Expuesta → 50 en su lugar») sino +10 por cada punto
    // del contador. A 3 golpes rinde 60 (antes 50) y a 1 golpe 40; el gradiente premia dejar pasar
    // el multi-hit en vez de premiar «el enemigo atacó».
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("NpCharge", 30), new DynamicVar("PerExposure", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<ExposedPower>()];
    protected override bool ShouldGlowGoldInternal => Exposed;

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        NpCharge.Gain(context, Owner.Creature,
            DynamicVars["NpCharge"].IntValue + DynamicVars["PerExposure"].IntValue * Exposures, this);

    protected override void OnUpgrade() => DynamicVars["NpCharge"].UpgradeValueBy(20m);
}

/// <summary>Segunda Línea (#12) — Bloqueo con rider de Forma 3.</summary>
public sealed class SecondLine() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(8m, ValueProp.Move), new DynamicVar("GuardianBlock", 12)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<GuardianFormPower>()];
    protected override bool ShouldGlowGoldInternal => IsGuardian;

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        IsGuardian
            ? CreatureCmd.GainBlock(
                Owner.Creature, DynamicVars["GuardianBlock"].BaseValue, DynamicVars.Block.Props, cardPlay)
            : CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
        DynamicVars["GuardianBlock"].UpgradeValueBy(4m);
    }
}

/// <summary>Evacuación de Personal (#13) — defensa pura.</summary>
public sealed class PersonnelEvacuation() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(10m, ValueProp.Move)];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(4m);
}

/// <summary>Directiva a Chaldea (#14) — co-op: un jugador roba, la Directora cobra su Carga NP.</summary>
public sealed class ChaldeaDirective() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyPlayer)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2), new DynamicVar("NpCharge", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var target = cardPlay.Target?.Player ?? Owner;
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, target);
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>Orden de Confiscación (#15) — 0⚡: el medidor se gasta como consistencia.</summary>
public sealed class ConfiscationOrder() : OlgaCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public const int ChargeCost = 30;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(2), new DynamicVar("ChargeCost", ChargeCost)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];
    protected override bool IsPlayable => NpCharge.CanPay(Owner.Creature, ChargeCost, this);
    protected override bool ShouldGlowGoldInternal => IsMutable && IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (!await NpCharge.Spend(context, Owner.Creature, ChargeCost, this)) return;
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

/// <summary>Parte de Batalla (#16) — 0⚡, payoff puro de *Expuesta.</summary>
public sealed class BattleReport() : OlgaCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    // P3: la Carga se lee por contador (+10 por punto de Expuesta); las estrellas siguen siendo un
    // fijo condicionado a estar Expuesta. A 3 golpes son 30 NP + 10★ por 0⚡ (antes 20 + 10).
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("PerExposure", 10), new DynamicVar("Stars", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ExposedPower>(), HoverTipFactory.FromPower<NpChargePower>()];
    protected override bool ShouldGlowGoldInternal => Exposed;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var exposures = Exposures;
        if (exposures <= 0) return;
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["PerExposure"].IntValue * exposures, this);
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Stars"].UpgradeValueBy(10m);
}

/// <summary>
/// Veda de Regeneración (#17) — Habilidad que PEGA (patrón CaptureSpirit / DecreeCard.HitAsync) y deja
/// *Bloqueo *de *Curación: la respuesta anti-jefe del pool. Por TIPO no es Ataque: no critica, no
/// dispara riders de «jugaste un Ataque» ni bonos de comando.
/// </summary>
public sealed class RegenerationBan() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6m, ValueProp.Move), new PowerVar<HealBlockPower>("Turns", 2m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<HealBlockPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var target = cardPlay.Target;
        VfxCmd.PlayOnCreatureCenter(target, "vfx/vfx_dramatic_stab");
        await CreatureCmdCompatibility.Damage(
            context, target, DynamicVars.Damage.BaseValue, ValueProp.Move, Owner.Creature, this, cardPlay);
        if (target.IsDead) return;
        await HealBlockApi.Apply(
            context, target, DynamicVars["Turns"].IntValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["Turns"].UpgradeValueBy(1m);
    }
}

/// <summary>Oficina de la Directora (#18) — Bloqueo chico con estrellas.</summary>
public sealed class DirectorsOffice() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(6m, ValueProp.Move), new DynamicVar("Stars", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CritStarsPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
        DynamicVars["Stars"].UpgradeValueBy(10m);
    }
}

/// <summary>Una Billonésima Parte (#19) — finisher: si el golpe mata, el medidor salta 50.</summary>
public sealed class OneTrillionth() : OlgaCommandCard(
    3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy, CommandType.Buster)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(24m, ValueProp.Move), new DynamicVar("NpCharge", 50)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    /// <summary>Glow cuando ALGÚN enemigo vivo entra en el rango de muerte del golpe base.</summary>
    protected override bool ShouldGlowGoldInternal =>
        IsMutable && Owner?.Creature?.CombatState?.Enemies.Any(
            enemy => !enemy.IsDead && enemy.CurrentHp <= DynamicVars.Damage.BaseValue) == true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var target = cardPlay.Target;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(target)
            .WithHitFx("vfx/vfx_heavy_blunt").Execute(context);
        if (target.IsDead)
            await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}

/// <summary>Requisitoria (#20) — frontload de Carga NP; mejorada, gratis.</summary>
public sealed class Requisition() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("NpCharge", 50)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

/// <summary>Salen Más Estrellas (#21) — frontload de estrellas; mejorada, gratis.</summary>
public sealed class EvenMoreStars() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Stars", 50)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CritStarsPower>()];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

/// <summary>Guardaespaldas Involuntaria (#22) — co-op: Bloqueo repartido y Carga NP para ella.</summary>
public sealed class ReluctantBodyguard() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyPlayer)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(5m, ValueProp.Move), new DynamicVar("NpCharge", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        // En solitario no hay otro jugador: la carta rinde el Bloqueo propio y la Carga NP.
        if (cardPlay.Target is { } ally && ally != Owner.Creature && !ally.IsDead)
            await CreatureCmd.GainBlock(ally, DynamicVars.Block.BaseValue, DynamicVars.Block.Props, cardPlay);
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);
}

/// <summary>Puesto de la Protectora (#23) — Poder: Bloqueo al cerrar tu turno, más como Protectora.</summary>
public sealed class SentinelsPost() : OlgaCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<SentinelsPostPower>("Block", 2m), new DynamicVar("GuardianBlock", 5)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<GuardianFormPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SentinelsPostPower>(
            context, Owner.Creature, DynamicVars["Block"].BaseValue, Owner.Creature, this);
        // El valor de Protectora se hornea en el power (acumula si el Puesto se repite).
        if (Owner.Creature.GetPower<SentinelsPostPower>() is { } power)
            power.GuardianBlock += DynamicVars["GuardianBlock"].IntValue;
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
        DynamicVars["GuardianBlock"].UpgradeValueBy(3m);
    }
}

/// <summary>Inspección Sorpresa (#24) — Quick barata que cicla.</summary>
public sealed class SurpriseInspection() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy, CommandType.Quick)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6m, ValueProp.Move), new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_starry_impact").Execute(context);
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

/// <summary>Cierre de Ejercicio (#25) — los dos recursos de una, cara.</summary>
public sealed class FiscalClose() : OlgaCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("NpCharge", 30), new DynamicVar("Stars", 30)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["NpCharge"].UpgradeValueBy(20m);
}

/// <summary>
/// Anexo al Decreto (#26) — 0⚡ Agotar: escribe *Anexo *Pendiente, que el próximo *Decreto consume.
/// El cap global de +15 entre todos los bonos lo computa el Decreto, no esta carta (§14.4).
/// </summary>
public sealed class DecreeAnnex() : OlgaCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PendingAnnexPower>("Bonus", 10m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PendingAnnexPower>(), HoverTipFactory.FromPower<AuthorityPower>()];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        PowerCmd.Apply<PendingAnnexPower>(
            context, Owner.Creature, DynamicVars["Bonus"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars["Bonus"].UpgradeValueBy(10m);
}

/// <summary>Conocé Tu Lugar (#27) — el ÚNICO debuff del pool (regla anti-strip), con Carga NP.</summary>
public sealed class KnowYourPlace() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<VulnerablePower>("Vulnerable", 2m), new DynamicVar("NpCharge", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        if (!cardPlay.Target.IsDead)
            await PowerCmd.Apply<VulnerablePower>(
                context, cardPlay.Target, DynamicVars["Vulnerable"].BaseValue, Owner.Creature, this);
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Vulnerable"].UpgradeValueBy(1m);
}

/// <summary>Apuntar y Derribar (#28) — Agotar: un Crítico Listo servido y estrellas para el siguiente.</summary>
public sealed class AimAndTakeDown() : OlgaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("CritReady", 1), new DynamicVar("Stars", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<CritReadyPower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await Criticals.GrantReady(context, Owner.Creature, DynamicVars["CritReady"].IntValue, this);
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Stars"].UpgradeValueBy(10m);
}
