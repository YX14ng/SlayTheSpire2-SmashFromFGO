using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Common;

/// <summary>
/// Lecturas puras compartidas por las comunes que no viven en <see cref="OlgaCard"/> porque sólo las
/// usa este lote. Todas con la misma guarda que los helpers de la base: los getters de glow se
/// consultan FUERA de combate sobre el modelo canónico, donde <c>Owner</c> tira
/// <c>CanonicalModelException</c> (que ningún <c>?.</c> atrapa).
/// </summary>
internal static class CommonGlow
{
    /// <summary>«Va a criticar»: predicción pura de FGOCore (Crítico Listo o 50★ en el banco).</summary>
    public static bool WillCrit(OlgaCard card) =>
        card.IsMutable && card.Owner?.Creature is { } owner && Criticals.WillCrit(owner, card);

    /// <summary>Algún enemigo golpeable tiene intención de Ataque (patrón vanilla GoForTheEyes).</summary>
    public static bool AnyAttackIntent(OlgaCard card) =>
        card.IsMutable && card.Owner?.Creature?.CombatState?.HittableEnemies
            .Any(enemy => enemy.Monster?.IntendsToAttack ?? false) == true;

    /// <summary>El objetivo va a atacar. Se lee ANTES de pegar: matarlo le borra el próximo movimiento.</summary>
    public static bool IntendsToAttack(Creature? target) => target?.Monster?.IntendsToAttack ?? false;

    /// <summary>Enemigos vivos y golpeables (para el reparto de las cartas de área).</summary>
    public static int OpponentCount(OlgaCard card) =>
        Math.Max(1, card.IsMutable ? card.Owner?.Creature?.CombatState?.HittableEnemies.Count ?? 1 : 1);
}

// ---------------------------------------------------------------------------------------------
// §12.1 #1 — Olga Gazer
// ---------------------------------------------------------------------------------------------

/// <summary>
/// Olga Gazer — Ataque Arts: !D! de daño y +!NpCharge! de Carga NP; contra una *Amenaza, +!ThreatNpCharge!
/// más. La lectora de Amenaza más barata del pool: enseña el mapa de la caza en la primera sala.
/// </summary>
public sealed class OlgaGazer() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, CommandType.Arts)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7m, ValueProp.Move),
        new DynamicVar("NpCharge", 10),
        new DynamicVar("ThreatNpCharge", 10)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<ThreatToHumanityPower>()];

    protected override bool ShouldGlowGoldInternal => ThreatPresent;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var threat = IsThreat(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash").Execute(context);
        var np = DynamicVars["NpCharge"].IntValue + (threat ? DynamicVars["ThreatNpCharge"].IntValue : 0);
        await NpCharge.Gain(context, Owner.Creature, np, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["NpCharge"].UpgradeValueBy(10m);
    }
}

// ---------------------------------------------------------------------------------------------
// §12.1 #2 — Mi Estrella Se Usa Así
// ---------------------------------------------------------------------------------------------

/// <summary>
/// Mi Estrella Se Usa Así — Ataque Quick: !D! de daño y +!Stars!★; si estás *Expuesta, +!ExposedStars!★
/// más. Paga la exposición en el recurso que no cobra el Reactor.
/// </summary>
public sealed class ThisIsHowIUseMyStar() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, CommandType.Quick)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move),
        new DynamicVar("Stars", 10),
        new DynamicVar("ExposedStars", 10)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<CritStarsPower>(), HoverTipFactory.FromPower<ExposedPower>()];

    protected override bool ShouldGlowGoldInternal => Exposed;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // Se lee ANTES de pegar: el marcador no cambia con tu propio golpe, pero mantenemos el orden
        // del roster (foto del estado antes de resolver).
        var exposed = Exposed;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_starry_impact").Execute(context);
        var stars = DynamicVars["Stars"].IntValue + (exposed ? DynamicVars["ExposedStars"].IntValue : 0);
        await CritStars.Gain(context, Owner.Creature, stars, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["Stars"].UpgradeValueBy(10m);
    }
}

// ---------------------------------------------------------------------------------------------
// §12.1 #3-#4 — los espejos 0⚡ (★→NP y NP→★)
// ---------------------------------------------------------------------------------------------

/// <summary>
/// Mandato Menor — Habilidad 0⚡: gastá !StarCost!★ y obtené !NpCharge! de Carga NP. Espejo exacto de
/// <see cref="DamageReport"/>: con los dos en común ningún medidor se estanca. La mejora baja el
/// insumo a 40 y deja la salida fija en 50 (parche 6: +10 neto por jugada, no +20).
/// </summary>
public sealed class MinorMandate() : OlgaCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("StarCost", 50), new DynamicVar("NpCharge", 50)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<CritStarsPower>(), HoverTipFactory.FromPower<NpChargePower>()];

    protected override bool IsPlayable => CritStars.CanPay(Owner.Creature, DynamicVars["StarCost"].IntValue);
    protected override bool ShouldGlowGoldInternal => IsMutable && IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (!await CritStars.Spend(context, Owner.Creature, DynamicVars["StarCost"].IntValue, this)) return;
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["StarCost"].UpgradeValueBy(-10m);
}

/// <summary>
/// Informe de Daños — Habilidad 0⚡: gastá !NpCost! de Carga NP y obtené !Stars!★. Espejo de
/// <see cref="MinorMandate"/>. <c>NpCharge.Current</c> y NO <c>CanPay</c>: CanPay devuelve true con un
/// <c>INpCostWaiver</c> activo y esto no es una carta-NP.
/// </summary>
public sealed class DamageReport() : OlgaCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("NpCost", 50), new DynamicVar("Stars", 50)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    protected override bool IsPlayable => NpCharge.Current(Owner.Creature) >= DynamicVars["NpCost"].IntValue;
    protected override bool ShouldGlowGoldInternal => IsMutable && IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (!await NpCharge.Spend(context, Owner.Creature, DynamicVars["NpCost"].IntValue, this)) return;
        // El banco topa en 100★ (CritStarsPower.Max): a 60★ o más, el excedente del espejo se pierde.
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["NpCost"].UpgradeValueBy(-10m);
}

// ---------------------------------------------------------------------------------------------
// §12.1 #5-#7 — presupuesto y defensa
// ---------------------------------------------------------------------------------------------

/// <summary>Presupuesto Auxiliar — Habilidad: +!NpCharge! de Carga NP y robás !C!.</summary>
public sealed class AuxiliaryBudget() : OlgaCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("NpCharge", 20), new CardsVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars["NpCharge"].UpgradeValueBy(10m);
}

/// <summary>
/// Partida de Defensa — Habilidad: !B! de Bloqueo y +!NpCharge! de Carga NP. La mejora sube SÓLO el
/// Bloqueo: la tabla §12.1 repite «+10» sin cambiarlo.
/// </summary>
public sealed class DefenseAppropriation() : OlgaCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(5m, ValueProp.Move), new DynamicVar("NpCharge", 10)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);
}

/// <summary>
/// Guardia a Desgano — Habilidad: !B! de Bloqueo; si estás *Expuesta, además +!NpCharge! de Carga NP.
/// El Bloqueo tapa el golpe de ESTE turno; el cobro es por el golpe del turno pasado.
/// </summary>
public sealed class GrudgingGuard() : OlgaCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(6m, ValueProp.Move), new DynamicVar("NpCharge", 20)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ExposedPower>(), HoverTipFactory.FromPower<NpChargePower>()];

    protected override bool ShouldGlowGoldInternal => Exposed;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var exposed = Exposed;
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        if (exposed) await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);
}

// ---------------------------------------------------------------------------------------------
// §12.1 #8-#10 — golpes
// ---------------------------------------------------------------------------------------------

/// <summary>Nada Mal, Nada Mal — Ataque Buster: !D! de daño; si estás *Expuesta, +!Stars!★.</summary>
public sealed class NotBadNotBad() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, CommandType.Buster)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(12m, ValueProp.Move), new DynamicVar("Stars", 10)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ExposedPower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    protected override bool ShouldGlowGoldInternal => Exposed;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var exposed = Exposed;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt").Execute(context);
        if (exposed) await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4m);
}

/// <summary>
/// Olga Cutter — Ataque Quick: !D! de daño !Hits! veces y +!Stars!★. Multi-impacto = respuesta al
/// Buffer (cada impacto se come una carga).
/// </summary>
public sealed class OlgaCutter() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, CommandType.Quick)
{
    private const int HitCount = 2;
    public override int DamagePortions => HitCount;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(4m, ValueProp.Move),
        new DynamicVar("Hits", HitCount),
        new DynamicVar("Stars", 10)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CritStarsPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitCount(HitCount).OnlyPlayAnimOnce()
            .WithHitFx("vfx/vfx_dramatic_stab").Execute(context);
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m);
}

/// <summary>Lluvia de Plasma — Ataque Buster en área: !D! de daño a TODOS y +!NpCharge! de Carga NP.</summary>
public sealed class PlasmaShower() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies, CommandType.Buster)
{
    public override int DamagePortions => CommonGlow.OpponentCount(this);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6m, ValueProp.Move), new DynamicVar("NpCharge", 10)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var state = Owner.Creature.CombatState;
        if (state == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).TargetingAllOpponents(state)
            .WithHitFx("vfx/vfx_hyperbeam_impact").SpawningHitVfxOnEachCreature().Execute(context);
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

// ---------------------------------------------------------------------------------------------
// §12.1 #11 — Auditoría Relámpago
// ---------------------------------------------------------------------------------------------

/// <summary>
/// Auditoría Relámpago — Habilidad: robás !C!, descartás !Discard! y si lo descartado era un Ataque,
/// +!Stars!★. Patrón de descarte con selección del roster: <c>ToList</c> y lectura ANTES de
/// <c>CardCmd.Discard</c> — <c>FromHandForDiscard</c> devuelve un <c>IEnumerable</c> perezoso y el
/// descarte muta la mano.
/// </summary>
public sealed class FlashAudit() : OlgaCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(2), new DynamicVar("Discard", 1), new DynamicVar("Stars", 10)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CritStarsPower>()];

    // Glow cuando hay un Ataque en mano: la condición es reconocible sin abrir el selector.
    protected override bool ShouldGlowGoldInternal =>
        IsMutable && Owner is { } owner &&
        PileType.Hand.GetPile(owner).Cards.Any(card => card.Type == CardType.Attack);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
        // Anti-cuelgue: sin cartas en mano no hay selección posible (mazo y descarte vacíos).
        if (PileType.Hand.GetPile(Owner).Cards.Count <= 0) return;
        var selected = (await CardSelectCmd.FromHandForDiscard(context, Owner,
            new CardSelectorPrefs(SelectionScreenPrompt, 1, 1), null, this)).ToList();
        var discardedAttack = selected.Any(card => card.Type == CardType.Attack);
        await CardCmd.Discard(context, selected);
        if (discardedAttack) await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

// ---------------------------------------------------------------------------------------------
// §12.1 #12-#13 — frontload 0⚡ con Agotar
// ---------------------------------------------------------------------------------------------

/// <summary>Trámite Urgente — Habilidad 0⚡, Agotar: +!NpCharge! de Carga NP.</summary>
public sealed class UrgentPaperwork() : OlgaCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("NpCharge", 20)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);

    protected override void OnUpgrade() => DynamicVars["NpCharge"].UpgradeValueBy(10m);
}

/// <summary>Salen Estrellas — Habilidad 0⚡, Agotar: +!Stars!★.</summary>
public sealed class StarsAreComingOut() : OlgaCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Stars", 20)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CritStarsPower>()];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);

    protected override void OnUpgrade() => DynamicVars["Stars"].UpgradeValueBy(10m);
}

// ---------------------------------------------------------------------------------------------
// §12.1 #14-#15 — las dos lectoras de Crítico
// ---------------------------------------------------------------------------------------------

/// <summary>
/// La Medalla Es Mía — Ataque Buster: !D! de daño; si es Crítico, +!NpCharge! de Carga NP. La ÚNICA
/// Crítico→Carga NP del pool (A43). El auto-gasto de 50★ ocurre ANTES del <c>OnPlay</c>
/// (CriticalResolverPower), así que <c>IsCritical</c> ya es la foto definitiva.
/// </summary>
public sealed class GotTheMedal() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, CommandType.Buster)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(9m, ValueProp.Move), new DynamicVar("NpCharge", 20)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<CritStarsPower>(), HoverTipFactory.FromPower<NpChargePower>()];

    protected override bool ShouldGlowGoldInternal => CommonGlow.WillCrit(this);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var critical = Criticals.IsCritical(cardPlay);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt").Execute(context);
        if (critical) await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["NpCharge"].UpgradeValueBy(10m);
    }
}

/// <summary>Marine Satellite — Ataque Quick: !D! de daño; si es Crítico, +!Stars!★.</summary>
public sealed class MarineSatellite() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, CommandType.Quick)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(5m, ValueProp.Move), new DynamicVar("Stars", 20)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CritStarsPower>()];

    protected override bool ShouldGlowGoldInternal => CommonGlow.WillCrit(this);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var critical = Criticals.IsCritical(cardPlay);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_starry_impact").Execute(context);
        // El banco topa en 100★: con 50★ auto-gastados recién, este rider casi siempre entra entero.
        if (critical) await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["Stars"].UpgradeValueBy(10m);
    }
}

// ---------------------------------------------------------------------------------------------
// §12.1 #16 — ¡No Te Muevas!
// ---------------------------------------------------------------------------------------------

/// <summary>
/// ¡No Te Muevas! — Ataque Arts: !D! de daño y +!NpCharge! de Carga NP; si el objetivo tiene intención
/// de Ataque, +!AttackNpCharge! más. Única lectora de intención del pool: el mapa de la caza en chico.
/// <c>MonsterModel.IntendsToAttack</c> es la misma lectura que usa Go for the Eyes en vanilla.
/// </summary>
public sealed class DontMove() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, CommandType.Arts)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new DynamicVar("NpCharge", 10),
        new DynamicVar("AttackNpCharge", 10)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override bool ShouldGlowGoldInternal => CommonGlow.AnyAttackIntent(this);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // ANTES de pegar: si el golpe lo mata, su próximo movimiento deja de existir.
        var intends = CommonGlow.IntendsToAttack(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash").Execute(context);
        var np = DynamicVars["NpCharge"].IntValue + (intends ? DynamicVars["AttackNpCharge"].IntValue : 0);
        await NpCharge.Gain(context, Owner.Creature, np, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

// ---------------------------------------------------------------------------------------------
// §12.1 #17-#20
// ---------------------------------------------------------------------------------------------

/// <summary>Línea de Contención — Habilidad: !B! de Bloqueo y +!Stars!★.</summary>
public sealed class ContainmentLine() : OlgaCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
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

/// <summary>Reasignación de Fondos — Habilidad 0⚡: gastá !StarCost!★ y robá !C!.</summary>
public sealed class FundReallocation() : OlgaCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("StarCost", 20), new CardsVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CritStarsPower>()];

    protected override bool IsPlayable => CritStars.CanPay(Owner.Creature, DynamicVars["StarCost"].IntValue);
    protected override bool ShouldGlowGoldInternal => IsMutable && IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (!await CritStars.Spend(context, Owner.Creature, DynamicVars["StarCost"].IntValue, this)) return;
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars["StarCost"].UpgradeValueBy(-10m);
}

/// <summary>Bunker Horn — Ataque Buster: !D! de daño; contra una *Amenaza, +!ThreatBonus!.</summary>
public sealed class BunkerHorn() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, CommandType.Buster)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(10m, ValueProp.Move), new DynamicVar("ThreatBonus", 4)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ThreatToHumanityPower>()];

    protected override bool ShouldGlowGoldInternal => ThreatPresent;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var bonus = IsThreat(cardPlay.Target) ? DynamicVars["ThreatBonus"].BaseValue : 0m;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt").Execute(context);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["ThreatBonus"].UpgradeValueBy(2m);
    }
}

/// <summary>Torre de Radio — Ataque Arts en área: !D! de daño a TODOS y +!Stars!★.</summary>
public sealed class RadioTower() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies, CommandType.Arts)
{
    public override int DamagePortions => CommonGlow.OpponentCount(this);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(4m, ValueProp.Move), new DynamicVar("Stars", 10)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CritStarsPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var state = Owner.Creature.CombatState;
        if (state == null) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).TargetingAllOpponents(state)
            .WithHitFx("vfx/vfx_attack_lightning").SpawningHitVfxOnEachCreature().Execute(context);
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["Stars"].UpgradeValueBy(10m);
    }
}
