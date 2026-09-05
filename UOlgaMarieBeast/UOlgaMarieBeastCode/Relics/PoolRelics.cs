using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Threats;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Relics;

/// <summary>
/// Garantía de Cumplimiento (履約保証, parche 13 del balance): al convertir tu Carga NP en Autoridad,
/// ganás 10 Estrellas Críticas por carga (máx. 50).
///
/// **P1 (2026-09-05): paga en estrellas, no en Bloqueo.** El Bloqueo de la conversión apagaba el
/// Reactor y Desdén Absoluto justo en el turno de la jugada más fuerte (D4); con el Decreto dual
/// el Bloqueo ya lo firma el jugador cuando quiere. A 250 de Carga son 50★ = un crítico, y §18 ya
/// asume 100★ en banco: no mueve el pico. Cambia el pago, no la razón del parche 13 (sigue sin
/// subsidiar la banca: la recompensa es por convertir, no por ahorrar).
/// </summary>
public sealed class PerformanceBond : OlgaRelic, IAuthorityListener
{
    public const int StarsPerCharge = 10;

    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Stars", StarsPerCharge)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<AuthorityPower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    public async Task AfterAuthorityOpened(
        PlayerChoiceContext context, Creature owner, int charges, int tier, CardModel? source)
    {
        if (owner != Owner.Creature || charges <= 0) return;
        Flash();
        await CritStars.Gain(context, Owner.Creature, StarsPerCharge * charges, null);
    }
}

// ---------------------------------------------------------------------------------------------
// §13 #7-#12 — reliquias de pool. Todas cargan el MISMO medidor que el resto del kit (Carga NP):
// la identidad de U-Olga es «el presupuesto se ejecuta solo», así que ninguna paga en recursos
// que ella no sepa gastar.
//
// Los bits de turno que usan estas reliquias (DirectorsTeaArts, BudgetScaleSpent) viven en el mapa
// canónico de Extensions/OlgaCombatBits.cs, NO como constantes locales: los offsets 7 y 8 ya los
// tomaron RulerOfThisPlanetPower y DirectorsCustodyPower, y compartir offset hace que una fuente
// consuma el «una vez por turno» de la otra.
// ---------------------------------------------------------------------------------------------

/// <summary>
/// ¿Esta sala cuenta como sala de *Amenaza*? El marcado real lo hace <see cref="ThreatMarking"/>
/// desde el <c>BeforeCombatStartLate</c> de la starter, pero el orden entre reliquias en
/// <c>player.Relics</c> NO está garantizado: si la starter todavía no corrió, ninguna Amenaza tiene
/// el marcador puesto y una lectura ingenua daría falso. Por eso, cuando el marcado aún no pasó, se
/// reevalúa el MISMO criterio de <c>ThreatMarking.MarkAsync</c> (jefe siempre; Estrella siempre;
/// élite sólo como fallback cuando la run no tiene ningún monstruo de otro mod cargado). Lectura
/// pura: no aplica poderes ni toca el estado del combate.
/// </summary>
internal static class OlgaThreatSense
{
    public static bool ThreatInRoom(Creature owner)
    {
        if (ThreatMarking.HasThreat(owner)) return true;
        var state = owner.CombatState;
        if (state == null) return false;
        var roomType = state.Encounter?.RoomType;
        if (roomType == RoomType.Boss) return true;
        var alive = state.Enemies.Where(enemy => !enemy.IsDead).ToList();
        if (alive.Count == 0) return false;
        if (alive.Any(ThreatMarking.IsStar)) return true;
        return roomType == RoomType.Elite && !ThreatMarking.CustomMonstersLoaded();
    }
}

/// <summary>
/// Té de la Directora (§13 #7) — la primera carta Arts de cada turno paga +10 Carga NP. Arts ya
/// carga por sí sola vía <c>CommandBonusPower</c>; esto es un segundo sorbo, no un reemplazo.
/// El «una por turno» vive en el bit de turno 7, que <c>FgoTurnState</c> limpia al empezar tu turno.
/// </summary>
public sealed class DirectorsTea : OlgaRelic
{
    public const int NpPerArts = 10;


    public override RelicRarity Rarity => RelicRarity.Common;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("NpCharge", NpPerArts)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner) return;
        if (cardPlay.Card is not ICommandTyped { CommandType: CommandType.Arts }) return;
        var creature = Owner.Creature;
        if (creature.IsDead) return;
        if (FgoCombatState.GetTurn(creature, OlgaTurnBits.DirectorsTeaArts) == 1) return;
        await FgoCombatState.SetTurn(choiceContext, creature, OlgaTurnBits.DirectorsTeaArts, 1, cardPlay.Card);
        Flash();
        await NpCharge.Gain(choiceContext, creature, NpPerArts, cardPlay.Card);
    }
}

/// <summary>
/// Datos del Enemigo (§13 #8) — al empezar el combate, +10 Carga NP; contra una *Amenaza*, +20 en
/// su lugar (no se suman: el doc dice «en su lugar»).
/// </summary>
public sealed class EnemyData : OlgaRelic
{
    public const int BaseNp = 10;
    public const int ThreatNp = 20;

    public override RelicRarity Rarity => RelicRarity.Common;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("NpCharge", BaseNp), new DynamicVar("ThreatNp", ThreatNp)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<ThreatToHumanityPower>()
    ];

    public override async Task BeforeCombatStartLate()
    {
        var creature = Owner.Creature;
        var amount = OlgaThreatSense.ThreatInRoom(creature) ? ThreatNp : BaseNp;
        Flash();
        await NpCharge.Gain(creature, amount, null);
    }
}

/// <summary>
/// Insignia de Chaldea (§13 #9) — al entrar a un combate contra una *Amenaza*: +20 Carga NP y +10
/// Estrellas Críticas. Fuera de esas salas no hace nada (es la reliquia de la caza, no del relleno).
/// </summary>
public sealed class ChaldeaBadge : OlgaRelic
{
    public const int ThreatNp = 20;
    public const int ThreatStars = 10;

    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("NpCharge", ThreatNp), new DynamicVar("Stars", ThreatStars)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<CritStarsPower>(),
        HoverTipFactory.FromPower<ThreatToHumanityPower>()
    ];

    public override async Task BeforeCombatStartLate()
    {
        var creature = Owner.Creature;
        if (!OlgaThreatSense.ThreatInRoom(creature)) return;
        Flash();
        var context = new BlockingPlayerChoiceContext();
        await NpCharge.Gain(context, creature, ThreatNp, null);
        await CritStars.Gain(context, creature, ThreatStars, null);
    }
}

/// <summary>
/// Balanza del Presupuesto (§13 #10) — la primera vez por turno que gastás 50 Estrellas Críticas:
/// +10 Carga NP.
///
/// DECISIÓN DE IMPLEMENTACIÓN (el doc dejaba abierta la fuente del evento): FGOCore NO tiene un
/// evento de «gasto de estrellas». <c>ICriticalConsumedListener</c> existe pero sólo cubre el
/// crítico global, y deja afuera el gasto directo de Mandato Menor; el hook vanilla
/// <c>AfterStarsSpent</c> es de otro recurso (las Estrellas del juego base), no de
/// <see cref="CritStarsPower"/>. Se escucha entonces el hook genérico
/// <c>AfterPowerAmountChanged</c> filtrando por el power del banco: cubre a la vez el crítico
/// (<c>CritStars.Spend</c>) y cualquier carta que gaste 50★ a mano, sin acoplar la reliquia a
/// ninguna carta concreta del pool. El parche 6 (Mandato Menor+ gasta 40★) queda respetado solo:
/// 40 no llega al umbral y no dispara — que es exactamente lo que pide la nota ⁴ de §13.
/// </summary>
public sealed class BudgetScale : OlgaRelic
{
    public const int NpPerSpend = 10;

    /// <summary>Umbral del gasto que factura: el costo estándar de la keyword Crítico (50★).</summary>
    public const int StarCost = CritStarsPower.CritCost;


    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("NpCharge", NpPerSpend), new DynamicVar("Stars", StarCost)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (power is not CritStarsPower stars || stars.Owner != Owner.Creature) return;
        if (amount > -StarCost) return;
        // El auto-tope del banco (Amount > 100 → 100) también llega acá como delta negativo. Se
        // descarta porque aterriza EXACTAMENTE en el máximo, cosa que ningún gasto real hace: para
        // gastar hay que tener ≤ 100 y el resultado queda estrictamente por debajo.
        if (stars.Amount >= CritStarsPower.Max) return;
        var creature = Owner.Creature;
        if (creature.IsDead) return;
        if (FgoCombatState.GetTurn(creature, OlgaTurnBits.BudgetScaleSpent) == 1) return;
        // El bit primero: NpCharge.Gain vuelve a entrar por este mismo hook (con otro power).
        await FgoCombatState.SetTurn(choiceContext, creature, OlgaTurnBits.BudgetScaleSpent, 1, cardSource);
        Flash();
        await NpCharge.Gain(choiceContext, creature, NpPerSpend, cardSource);
    }
}

/// <summary>
/// Seguro Laboral de Chaldea (§13 #12) — la primera vez por combate que un golpe te saca 10 o más
/// de Vida sin bloquear: +20 Carga NP y 5 de Bloqueo. Respeta el candado de §11.2.3: la Vida
/// imparable que paga 驚天動地 no cobra el seguro (el pago es voluntario, no un accidente laboral).
/// </summary>
public sealed class ChaldeaStaffInsurance : OlgaRelic
{
    public const int HpThreshold = 10;
    public const int NpPayout = 20;
    public const int BlockPayout = 5;

    public override RelicRarity Rarity => RelicRarity.Shop;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Threshold", HpThreshold), new DynamicVar("NpCharge", NpPayout),
        new DynamicVar("Block", BlockPayout)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.Static(StaticHoverTip.Block)];

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        // TODO *(a confirmar)*: «un golpe» se lee como CUALQUIER daño sin bloquear de 10+, no sólo
        // un Ataque enemigo (§13 #12 no lo acota, a diferencia del Reactor de Maná, que sí exige
        // props.IsPoweredAttack() + dealer enemigo). Con este criterio un tic de veneno de 10 cobra
        // el seguro. Si el usuario prefiere el candado estricto, sumar aquí el mismo par de guardas.
        if (target != Owner.Creature || result.UnblockedDamage < HpThreshold) return;
        if (OlgaExposure.IsPayingUnstoppable(target)) return;
        if (FgoCombatState.GetCombat(target, OlgaCombatBits.StaffInsuranceUsed) == 1) return;
        await FgoCombatState.SetCombat(
            choiceContext, target, OlgaCombatBits.StaffInsuranceUsed, 1, cardSource);
        Flash();
        await NpCharge.Gain(choiceContext, target, NpPayout, cardSource);
        await CreatureCmd.GainBlock(target, BlockPayout, ValueProp.Move, null);
    }
}
