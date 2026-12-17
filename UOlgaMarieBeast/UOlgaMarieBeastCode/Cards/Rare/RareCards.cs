using FGOCore.FGOCoreCode.Seal;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Rare;

/// <summary>Autoridad Delegada — Poder: tus Decretos pegan +!Bonus!. Mejora: y al jugar un Decreto, +10★.</summary>
public sealed class DelegatedAuthority() : OlgaCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DelegatedAuthorityPower>("Bonus", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<DelegatedAuthorityPower>(), HoverTipFactory.FromKeyword(OlgaKeywords.Decreto)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DelegatedAuthorityPower>(
            context, Owner.Creature, DynamicVars["Bonus"].BaseValue, Owner.Creature, this);
        if (IsUpgraded && Owner.Creature.GetPower<DelegatedAuthorityPower>() is { } power)
            power.GrantsStars = true;
    }

    // La mejora sólo agrega el rider de estrellas (texto +…+ de SimpleLoc); se lee IsUpgraded al jugar.
    protected override void OnUpgrade() { }
}

// =============================================================================================
// §12.3 — las 19 raras restantes. Orden de la tabla del doc (la #4, Autoridad Delegada, arriba).
// =============================================================================================

/// <summary>
/// Sin Precedentes EX (空前絶後 EX, H1 de las Formas 1-2) — el reset con demérito: tirás la mano
/// entera, robás otras tantas y cobrás !Stars! Estrellas Críticas; a cambio, el próximo turno robás
/// !Penalty! cartas menos (<see cref="UnparalleledFatiguePower"/>, <c>ModifyHandDraw</c> absoluto).
/// <c>CardCmd.DiscardAndDraw</c> (patrón vanilla <c>CalculatedGamble</c>) espera a robar para
/// disparar los hooks de descarte, así que un Sly no se pierde el viaje.
/// </summary>
public sealed class UnparalleledEx() : OlgaCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Stars", 20),
        new PowerVar<UnparalleledFatiguePower>("Penalty", 1)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [StarsHoverTip, HoverTipFactory.FromPower<UnparalleledFatiguePower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var hand = PileType.Hand.GetPile(Owner).Cards.ToList();
        if (hand.Count > 0) await CardCmd.DiscardAndDraw(context, hand, hand.Count);
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
        await PowerCmd.Apply<UnparalleledFatiguePower>(
            context, Owner.Creature, DynamicVars["Penalty"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Stars"].UpgradeValueBy(10);
    }
}

/// <summary>
/// Ultra Manifiesto EX (究極宣言 EX) — la respuesta anti-jefe del pool: *Sello *de *Habilidad
/// !Turns! turno a TODOS los enemigos (resolver compartido <see cref="SkillSeal"/> de FGOCore, que
/// además aturde en el acto al que ya venía intencionando una habilidad) y +!NpCharge! de Carga NP.
/// </summary>
public sealed class UltraManifestEx() : OlgaCard(1, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies), INpDependentCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<SkillSealPower>("Turns", SkillSeal.DefaultDuration), new DynamicVar("NpCharge", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<SkillSealPower>(), NpHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (Owner.Creature.CombatState is { } state)
        {
            var turns = DynamicVars["Turns"].IntValue;
            foreach (var enemy in state.HittableEnemies)
            {
                await SkillSeal.Apply(context, enemy, turns, Owner.Creature, this);
            }
        }
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["NpCharge"].UpgradeValueBy(10);
}

/// <summary>
/// Regente del Planeta (統治此星者) — Poder *Mal: !Stars! Estrellas Críticas al inicio de tu turno y
/// +!CritBonus! al daño base de tu primer Crítico del turno. Como Protectora conserva las estrellas
/// y pierde el rider (parche 35: se imprimen los dos modos, nunca un «+0»).
/// </summary>
public sealed class RulerOfThisPlanet() : OlgaCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<RulerOfThisPlanetPower>("Stars", 10),
        new DynamicVar("CritBonus", RulerOfThisPlanetPower.MalCritBonus)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<RulerOfThisPlanetPower>(), StarsHoverTip,
        HoverTipFactory.FromKeyword(OlgaKeywords.Mal), HoverTipFactory.FromKeyword(OlgaKeywords.Protectora)
    ];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        PowerCmd.Apply<RulerOfThisPlanetPower>(
            context, Owner.Creature, DynamicVars["Stars"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars["Stars"].UpgradeValueBy(10);
}

/// <summary>
/// Maná Tan Bien Guardado (好不容易攢下的魔力) — Poder: al consumir el medidor entero (el NP o la
/// conversión) cobrás !Stars! Estrellas Críticas y robás !Cards!. Suaviza el turno siguiente al
/// vaciado, que es el más flaco del ciclo.
/// </summary>
public sealed class AllThatSavedUpMana() : OlgaCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<AllThatSavedUpManaPower>("Stars", 20),
        new CardsVar(AllThatSavedUpManaPower.DrawCount)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<AllThatSavedUpManaPower>(), NpHoverTip
    ];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        PowerCmd.Apply<AllThatSavedUpManaPower>(
            context, Owner.Creature, DynamicVars["Stars"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars["Stars"].UpgradeValueBy(10);
}

/// <summary>
/// Forcejeo Inútil (徒労の抵抗) — Poder *Mal: al final de tu turno, si estás *Expuesta, +!Strength!
/// de Fuerza (una sola vez en todo el combate). Como Protectora, !GuardianBlock! de Bloqueo en su
/// lugar — sin tope, porque el Bloqueo se va solo. Mejorada suma !NpCharge! de Carga NP.
/// </summary>
public sealed class FutileStruggle() : OlgaCard(1, CardType.Power, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    public const int UpgradeNp = 10;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StrengthPower>("Strength", 1m),
        new DynamicVar("GuardianBlock", FutileStrugglePower.GuardianBlock),
        new DynamicVar("NpCharge", UpgradeNp)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<FutileStrugglePower>(), HoverTipFactory.FromPower<ExposedPower>(),
        HoverTipFactory.FromKeyword(OlgaKeywords.Mal), HoverTipFactory.FromKeyword(OlgaKeywords.Protectora)
    ];
    // Sin glow: es un Poder y su condición se evalúa al final del turno (§12, precedente Zona de
    // Exclusión). Jugarlo mientras estás Expuesta no garantiza nada.

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<FutileStrugglePower>(context, Owner.Creature, 1m, Owner.Creature, this);
        if (IsUpgraded && Owner.Creature.GetPower<FutileStrugglePower>() is { } power)
            power.NpOnTrigger = UpgradeNp;
    }

    // La mejora sólo enciende el rider de Carga NP (texto +…+ de SimpleLoc); se lee IsUpgraded al jugar.
    protected override void OnUpgrade() { }
}

/// <summary>
/// Defensa del Storm Border (ストームボーダー防衛) — la pared gorda del pool: !B! de Bloqueo
/// (!GuardianBlock! como *Protectora) y **Retener**, la keyword vanilla, para poder guardarla al
/// turno del pico enemigo. A39: Retener, NUNCA Baluarte (ese es de Mash).
/// </summary>
public sealed class StormBorderDefense() : OlgaCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(18m, ValueProp.Move), new DynamicVar("GuardianBlock", 24)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<GuardianFormPower>()];
    protected override bool ShouldGlowGoldInternal => IsGuardian;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        // Preview: !B! muestra el número de Bestia aunque estés en Forma 3 (la carta imprime los dos
        // números, así que no miente). Un BlockVar con valor dependiente de la forma rompería el
        // modelo canónico, que se consulta fuera de combate.
        if (IsGuardian)
            await CreatureCmd.GainBlock(
                Owner.Creature, DynamicVars["GuardianBlock"].BaseValue, ValueProp.Move, cardPlay);
        else
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(6m);
        DynamicVars["GuardianBlock"].UpgradeValueBy(6m);
    }
}

/// <summary>
/// Asegurar Posición (居場所の確保) — !Buffer! Buffer (el power vanilla: el próximo golpe te deja en
/// 0 de Vida perdida) y +!NpCharge! de Carga NP. La respuesta al pico enemigo que no depende de
/// adivinar el número.
/// </summary>
public sealed class SecuringMyPosition() : OlgaCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<BufferPower>("Buffer", 1m), new DynamicVar("NpCharge", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<BufferPower>(), NpHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BufferPower>(
            context, Owner.Creature, DynamicVars["Buffer"].BaseValue, Owner.Creature, this);
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Buffer"].UpgradeValueBy(1m);
}

/// <summary>
/// Nuevo Accesorio (新しいアクセサリー) — Ataque Buster de cierre: !D! de daño y, contra una
/// *Amenaza, +!ThreatBonus! y +!NpCharge! de Carga NP. El finisher que además recarga para el
/// próximo pico.
/// </summary>
public sealed class NewAccessory() : OlgaCommandCard(
    2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy, CommandType.Buster), INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(20m, ValueProp.Move),
        new DynamicVar("ThreatBonus", 10),
        new DynamicVar("NpCharge", 20)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ThreatToHumanityPower>(), NpHoverTip];
    protected override bool ShouldGlowGoldInternal => ThreatPresent;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var threat = IsThreat(cardPlay.Target);
        var damage = DynamicVars.Damage.BaseValue + (threat ? DynamicVars["ThreatBonus"].BaseValue : 0m);
        await DamageCmd.Attack(damage)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt").Execute(context);
        if (threat) await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}

/// <summary>
/// Asimilación Planetaria (惑星同化) — Ataque Buster en área: !D! a TODOS y +!ManBonus! contra el
/// *atributo *Humano (las salas comunes), el mismo special que reparte el NP. Se resuelve enemigo por
/// enemigo porque el bono depende del objetivo (patrón del loop de <c>PlanetOlgaMarieUnleashed</c>).
/// </summary>
public sealed class PlanetaryAssimilation() : OlgaCommandCard(
    2, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies, CommandType.Buster)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(12m, ValueProp.Move), new DynamicVar("ManBonus", 4)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(OlgaKeywords.AtributoHumano)];
    protected override bool ShouldGlowGoldInternal =>
        IsMutable && Owner?.Creature?.CombatState?.Enemies.Any(
            enemy => !enemy.IsDead && FgoAttributes.Is(enemy, FgoAttribute.Man)) == true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (Owner.Creature.CombatState is not { } state) return;
        var bonus = DynamicVars["ManBonus"].BaseValue;
        foreach (var target in state.HittableEnemies)
        {
            if (target.IsDead) continue;
            var amount = DynamicVars.Damage.BaseValue + (FgoAttributes.Is(target, FgoAttribute.Man) ? bonus : 0m);
            VfxCmdCompatibility.PlayOnCreatureCenter(target, "vfx/vfx_attack_blunt");
            await CreatureCmdCompatibility.Damage(
                context, target, amount, ValueProp.Move, Owner.Creature, this, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["ManBonus"].UpgradeValueBy(2m);
    }
}

/// <summary>
/// Presupuesto Total (全額予算) — +!NpCharge! de Carga NP; en un combate con una *Amenaza, !ThreatNp!
/// en su lugar (parche 8: el rider anti-Amenaza no se mejora, sólo el número base). El frontload que
/// convierte una sala de jefe en un pico de turno 2.
/// </summary>
public sealed class FullBudget() : OlgaCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("NpCharge", 50), new DynamicVar("ThreatNp", 100)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [NpHoverTip, HoverTipFactory.FromPower<ThreatToHumanityPower>()];
    protected override bool ShouldGlowGoldInternal => ThreatPresent;

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var np = ThreatPresent
            ? Math.Max(DynamicVars["ThreatNp"].IntValue, DynamicVars["NpCharge"].IntValue)
            : DynamicVars["NpCharge"].IntValue;
        return NpCharge.Gain(context, Owner.Creature, np, this);
    }

    protected override void OnUpgrade() => DynamicVars["NpCharge"].UpgradeValueBy(20);
}

/// <summary>
/// Reunión Matutina (朝礼) — Poder: robás !ExtraCards! carta adicional cada turno. Mejorada, además,
/// +!NpCharge! de Carga NP al inicio de tu turno. La consistencia pura, sin gate ni condición.
/// </summary>
public sealed class MorningBriefing() : OlgaCard(1, CardType.Power, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    public const int UpgradeNp = 10;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<MorningBriefingPower>("ExtraCards", 1m), new DynamicVar("NpCharge", UpgradeNp)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MorningBriefingPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<MorningBriefingPower>(
            context, Owner.Creature, DynamicVars["ExtraCards"].BaseValue, Owner.Creature, this);
        if (IsUpgraded && Owner.Creature.GetPower<MorningBriefingPower>() is { } power)
            power.NpOnTurnStart = UpgradeNp;
    }

    // La mejora sólo enciende el rider de Carga NP (texto +…+ de SimpleLoc); se lee IsUpgraded al jugar.
    protected override void OnUpgrade() { }
}

/// <summary>
/// Custodia de la Directora (所長の庇護) — Poder: la primera vez que perdés Vida cada turno, !Stars!
/// Estrellas Críticas y !GuardBlock! de Bloqueo. Paga en estrellas y no en Carga NP para no apilarse
/// con el Reactor de Maná, que ya cobra los mismos golpes.
/// </summary>
public sealed class DirectorsCustody() : OlgaCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public const int BaseBlock = 3;
    public const int UpgradedBlock = 5;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<DirectorsCustodyPower>("Stars", 10),
        new DynamicVar("GuardBlock", BaseBlock)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<DirectorsCustodyPower>(), HoverTipFactory.FromPower<ExposedPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DirectorsCustodyPower>(
            context, Owner.Creature, DynamicVars["Stars"].BaseValue, Owner.Creature, this);
        if (Owner.Creature.GetPower<DirectorsCustodyPower>() is { } power)
            power.BlockOnTrigger = DynamicVars["GuardBlock"].IntValue;
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Stars"].UpgradeValueBy(10);
        DynamicVars["GuardBlock"].UpgradeValueBy(UpgradedBlock - BaseBlock);
    }
}

/// <summary>
/// Tres, Dos, Uno (三、二、一！) — Poder con cuenta regresiva: dentro de !Turns! turnos llegan
/// !NpCharge! de Carga NP de golpe. Frontload a plazo fijo: se paga ahora y se cobra cuando el
/// medidor ya está a tiro.
/// </summary>
public sealed class ThreeTwoOne() : OlgaCard(1, CardType.Power, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ThreeTwoOnePower>("Turns", 3),
        new DynamicVar("NpCharge", ThreeTwoOnePower.NpPayload)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ThreeTwoOnePower>(), NpHoverTip];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        PowerCmd.Apply<ThreeTwoOnePower>(
            context, Owner.Creature, DynamicVars["Turns"].BaseValue, Owner.Creature, this);

    // Repeated upgrades must never create a zero-turn power that cannot trigger.
    protected override void OnUpgrade() =>
        DynamicVars["Turns"].UpgradeValueBy(-Math.Min(1m, Math.Max(0m, DynamicVars["Turns"].BaseValue - 1m)));
}

/// <summary>
/// Trono de la Bestia VII (獣Ⅶの王座) — Poder *Mal: +!EnergyGain!⚡ al inicio de tu turno. Como
/// *Protectora, !GuardianBlock! de Bloqueo en su lugar (parche 14: perder los Mal al levantarte
/// tiene que doler, y lo que más duele es la energía).
/// </summary>
public sealed class ThroneOfBeastVii() : OlgaCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ThroneOfBeastViiPower>("EnergyGain", 1),
        new DynamicVar("GuardianBlock", ThroneOfBeastViiPower.GuardianBlock)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ThroneOfBeastViiPower>(), EnergyHoverTip,
        HoverTipFactory.FromKeyword(OlgaKeywords.Mal), HoverTipFactory.FromKeyword(OlgaKeywords.Protectora)
    ];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        PowerCmd.Apply<ThroneOfBeastViiPower>(
            context, Owner.Creature, DynamicVars["EnergyGain"].BaseValue, Owner.Creature, this);

    // Mejora: cuesta 1⚡ en vez de 2 (§12.3 nota 3, a confirmar en playtest).
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

/// <summary>
/// Hora del Discurso (演説の時間) — la carta co-op del pool: TODOS los jugadores roban !Cards! y vos
/// cobrás +!NpCharge! de Carga NP. En solitario es un robo de 2 con recarga; en multijugador es el
/// pegamento del equipo. La mejora libera Energía para jugar lo robado; conserva Agotar.
/// </summary>
public sealed class SpeechTime() : OlgaCard(1, CardType.Skill, CardRarity.Rare, TargetType.AllAllies), INpDependentCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(2), new DynamicVar("NpCharge", 20)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [NpHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var cards = DynamicVars.Cards.IntValue;
        if (Owner.Creature.CombatState is { } state)
        {
            foreach (var ally in state.GetTeammatesOf(Owner.Creature)
                         .Where(creature => creature is { IsDead: false, IsPlayer: true }).ToList())
            {
                if (ally.Player is not { } player) continue;
                // Sin cartas en robo NI en descarte el robo sólo pinta el globito «no podés robar».
                if (PileType.Draw.GetPile(player).Cards.Count +
                    PileType.Discard.GetPile(player).Cards.Count <= 0) continue;
                await CardPileCmd.Draw(context, cards, player);
            }
        }
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

/// <summary>
/// Ultra Bestia (超獣) — Poder *Mal: el primer impacto de cada Ataque tuyo contra una *Amenaza pega
/// +!Bonus! (!GuardianBonus! como *Protectora). No toca al *Decreto, que es Habilidad y no Ataque
/// (§14.4 candado 4).
/// </summary>
public sealed class UltraBeast() : OlgaCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public const int BaseGuardianBonus = 1;
    public const int UpgradedGuardianBonus = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<UltraBeastPower>("Bonus", 3),
        new DynamicVar("GuardianBonus", BaseGuardianBonus)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<UltraBeastPower>(), HoverTipFactory.FromPower<ThreatToHumanityPower>(),
        HoverTipFactory.FromKeyword(OlgaKeywords.Mal), HoverTipFactory.FromKeyword(OlgaKeywords.Protectora)
    ];
    protected override bool ShouldGlowGoldInternal => ThreatPresent;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<UltraBeastPower>(
            context, Owner.Creature, DynamicVars["Bonus"].BaseValue, Owner.Creature, this);
        if (Owner.Creature.GetPower<UltraBeastPower>() is { } power)
            power.GuardianBonus = DynamicVars["GuardianBonus"].IntValue;
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Bonus"].UpgradeValueBy(2);
        DynamicVars["GuardianBonus"].UpgradeValueBy(UpgradedGuardianBonus - BaseGuardianBonus);
    }
}

/// <summary>
/// Cabeza de la Casa Animusphere (アニムスフィア家当主) — el capstone dual y el único Poder de la
/// rara que NO es *Mal: no se quita al levantarte, cambia de función. Como Bestia, +!NpCharge! de
/// Carga NP al inicio de tu turno; como *Protectora, tus cartas Buster pegan +!BusterBonus! por
/// impacto en su lugar.
/// </summary>
public sealed class HeadOfHouseAnimusphere() : OlgaCard(2, CardType.Power, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    public const int BaseBusterBonus = 1;
    public const int UpgradedBusterBonus = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<HeadOfHouseAnimuspherePower>("NpCharge", 10),
        new DynamicVar("BusterBonus", BaseBusterBonus)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<HeadOfHouseAnimuspherePower>(), NpHoverTip
    ];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<HeadOfHouseAnimuspherePower>(
            context, Owner.Creature, DynamicVars["NpCharge"].BaseValue, Owner.Creature, this);
        if (Owner.Creature.GetPower<HeadOfHouseAnimuspherePower>() is { } power)
            power.BusterBonus = DynamicVars["BusterBonus"].IntValue;
    }

    protected override void OnUpgrade()
    {
        DynamicVars["NpCharge"].UpgradeValueBy(10);
        DynamicVars["BusterBonus"].UpgradeValueBy(UpgradedBusterBonus - BaseBusterBonus);
    }
}

/// <summary>
/// Licencia Paga (有給休暇) — la ÚNICA curación del pool: curá !Heal! y cobrá +!NpCharge! de Carga
/// NP. Un personaje que paga Vida por diseño necesita exactamente una salida, no dos.
/// </summary>
public sealed class PaidLeave() : OlgaCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new HealVar(6m), new DynamicVar("NpCharge", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [NpHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Heal.UpgradeValueBy(3m);
        DynamicVars["NpCharge"].UpgradeValueBy(10);
    }
}

/// <summary>
/// U.F.O. — Ataque Quick de !Hits! impactos de !D!: el anti-Buffer del pool (cada impacto le come una
/// carga) y una fuente gorda de estrellas (+!Stars!).
/// </summary>
public sealed class Ufo() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy, CommandType.Quick)
{
    private const int Hits = 3;
    public override int DamagePortions => Hits;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3m, ValueProp.Move), new DynamicVar("Hits", Hits), new DynamicVar("Stars", 20)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [StarsHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitCount(Hits).OnlyPlayAnimOnce().WithHitFx("vfx/vfx_starry_impact").Execute(context);
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1m);
        DynamicVars["Stars"].UpgradeValueBy(10);
    }
}
