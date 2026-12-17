using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.CardRewardAlternatives;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Threats;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Meta;
using HarmonyLib;
using MegaCrit.Sts2.Core.Rooms;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Relics;

/// <summary>
/// Reactor de Maná (魔力炉心) — starter y motor: cada Ataque enemigo que te quita al menos 1 de
/// Vida paga +10 Carga NP, máximo 3 por turno (el 3 % canónico escrito como regla, acta §0). Un
/// golpe totalmente bloqueado no paga: el Bloqueo es un dial. Registra además TODA pérdida de Vida
/// (veneno incluido) en <see cref="OlgaExposure"/> para las cartas de exposición. Índice 0 de
/// <c>StartingRelics</c> + <see cref="GetUpgradeReplacement"/> (contrato Orobas de DECISIONS).
/// </summary>
public class ManaReactorCore : OlgaRelic, IGutsFloorBooster
{
    /// <summary>Vida con la que te levantás como Protectora (P2, denominación 10).</summary>
    public const int GutsFloor = 10;

    private bool _transformed;

    public override RelicRarity Rarity => RelicRarity.Starter;

    /// <summary>
    /// P2 «un Alzarse que sea línea y no consuelo»: el Reactor eleva el piso del Guts de 1 a
    /// <see cref="GutsFloor"/>. <c>GutsPower.Floor</c> recorre las reliquias del jugador y toma el
    /// máximo, así que el Hilo de Habetrot de otro personaje no se pisa con éste.
    ///
    /// **Gateado por el Guts armado**: sólo sube el piso mientras el Alzarse en juego sea
    /// <see cref="GuardianGutsPower"/> — el único Guts propio de U-Olga. Es la lectura conservadora:
    /// si algún día un Guts prestado (FGOCore, otro mod, un CE) entra en su combate, ese se levanta
    /// con su propio piso y no con el de la transformación. La alternativa «siempre 10» quedó
    /// descartada por eso, no por costo.
    /// </summary>
    public int ImproveFloor(int baseFloor) =>
        Owner.Creature.HasPower<GuardianGutsPower>() ? Math.Max(baseFloor, GutsFloor) : baseFloor;

    /// <summary>Se levantó como Protectora del Orden Humano en esta run (Forma 3, irreversible).</summary>
    [SavedProperty]
    public bool Transformed
    {
        get => _transformed;
        set { AssertMutable(); _transformed = value; }
    }

    private int _appendMask = OlgaAppends.Unset;

    /// <summary>
    /// 追加技能 materializados como estado de run (acta §6.ii): se copian del perfil al obtener la
    /// reliquia y nunca se vuelven a leer del JSON durante la run. -1 = todavía no materializado.
    /// </summary>
    [SavedProperty]
    public int AppendMask
    {
        get => _appendMask;
        set { AssertMutable(); _appendMask = value; }
    }

    private int _appendFreePoints = -1;
    private int _appendUnlockPoints = -1;

    [SavedProperty]
    public int AppendFreePoints
    {
        get => _appendFreePoints;
        set { AssertMutable(); _appendFreePoints = value; }
    }

    [SavedProperty]
    public int AppendUnlockPoints
    {
        get => _appendUnlockPoints;
        set { AssertMutable(); _appendUnlockPoints = value; }
    }

    public OlgaAppendSnapshot AppendSnapshot => new(AppendMask, AppendFreePoints, AppendUnlockPoints);

    public void ApplyAppendSnapshot(OlgaAppendSnapshot snapshot, bool preserveMask = false)
    {
        if (!snapshot.IsAvailable) return;
        if (!preserveMask || AppendMask == OlgaAppends.Unset) AppendMask = snapshot.Mask;
        AppendFreePoints = snapshot.FreePoints;
        AppendUnlockPoints = snapshot.UnlockPoints;
    }

    public override async Task AfterObtained()
    {
        await base.AfterObtained();
        if (!AppendSnapshot.IsAvailable && CanReadProfile())
            ApplyAppendSnapshot(OlgaAppendSnapshot.ReadProfile(), preserveMask: true);
    }

    /// <summary>
    /// El perfil de appends es LOCAL y de disco. <c>RunManager.FinalizeStartingRelics</c> corre en
    /// TODOS los clientes sobre las reliquias de TODOS los jugadores. Sólo una run con un jugador
    /// puede leer el perfil sin sincronización adicional. No usar LocalContext.IsMe ni esperar
    /// mensajes aquí: Launch asigna NetId y desactiva el buffer DESPUÉS de FinalizeStartingRelics.
    /// Co-op inicializa la foto en BeforeRoomEntered, antes de simular el combate.
    /// </summary>
    private bool CanReadProfile() => Owner.RunState.Players.Count == 1 &&
        RunManager.Instance.NetService?.Type != NetGameType.Replay;

    public override Task BeforeRoomEntered(AbstractRoom room) =>
        room is CombatRoom ? Task.CompletedTask : EnsureAppendSnapshot();

    public override Task AfterActEntered() => EnsureAppendSnapshot();

    private async Task EnsureAppendSnapshot()
    {
        if (AppendSnapshot.IsAvailable) return;
        var snapshot = await OlgaAppendSync.Exchange(Owner, OlgaAppendSnapshot.ReadProfile);
        // Saves anteriores tienen máscara pero no los campos de puntos: preservar sus appends.
        ApplyAppendSnapshot(snapshot, preserveMask: true);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<ExposedPower>()];

    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<OriginalOutput>();

    public override async Task BeforeCombatStartLate()
    {
        if (Owner.Relics.Any(relic => relic is OriginalOutput)) return;
        await InstallCombatSetup();
    }

    /// <summary>
    /// Arranque de combate compartido con la Ancient (contrato DECISIONS: reinstalar forma, motores y
    /// contadores): CommandBonus, marcado de Amenazas, y o bien la Forma 3 (si ya se levantó) o bien
    /// el Alzarse armado (sólo si hay Amenaza en la sala).
    /// </summary>
    protected async Task InstallCombatSetup()
    {
        var context = new BlockingPlayerChoiceContext();
        var creature = Owner.Creature;
        await CommandBonusPower.EnsureInstalled(creature);
        await ThreatMarking.MarkAsync(context, creature);
        await InstallAppends(context, creature);
        if (Transformed)
        {
            await FormSwitch.Enter<GuardianFormPower>(null, creature, null);
        }
        else if (ThreatMarking.HasThreat(creature) && !creature.HasPower<GuardianGutsPower>())
        {
            await PowerCmd.Apply<GuardianGutsPower>(context, creature, 1m, creature, null);
        }
    }

    /// <summary>追加技能: power visible con los appends activos + 魔力装填 (NP de arranque).</summary>
    private async Task InstallAppends(PlayerChoiceContext context, Creature creature)
    {
        // Sólo lee la foto. El replay se captura ANTES de BeforeRoomEntered y aún no registra
        // elecciones: un save viejo/debug con Unset espera a la próxima sala no combativa para
        // materializarse. No esperar red acá mientras el executor del replay sigue pausado.
        var active = OlgaAppends.ActiveCount(AppendMask);
        if (active <= 0) return;
        if (!creature.HasPower<AppendPower>())
            await PowerCmd.Apply<AppendPower>(context, creature, active, creature, null, silent: true);
        var np = OlgaAppends.MagicChargeNp(OlgaAppends.Level(AppendMask, AppendKind.MagicCharge));
        if (np > 0) await NpCharge.Gain(context, creature, np, null);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        ThreatMarking.Clear();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Re-marca cada inicio de fase: un add invocado a mitad de combate (o un Estrella de otro mod
    /// que entra por invocación) no pasa por <c>BeforeCombatStartLate</c> y sin esto nunca recibía
    /// Amenaza — el Alzarse gatea por el dealer, así que ese add mataba de verdad. Las dos llamadas
    /// son idempotentes (<c>HasPower</c>), y el Alzarse no se re-arma una vez transformada.
    /// </summary>
    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        var creature = Owner.Creature;
        if (creature.IsDead || creature.CombatState == null) return;
        await ThreatMarking.MarkAsync(context, creature);
        if (Transformed || !ThreatMarking.HasThreat(creature)) return;
        if (creature.HasPower<GuardianGutsPower>()) return;
        await PowerCmd.Apply<GuardianGutsPower>(context, creature, 1m, creature, null);
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner.Creature || result.UnblockedDamage < 1) return;
        await OlgaExposure.RegisterHpLoss(choiceContext, Owner.Creature, cardSource);
        // Sólo los Ataques de origen enemigo financian el Reactor (candado C del panel).
        if (!props.IsPoweredAttack() || dealer?.Monster == null) return;
        var ordinal = await OlgaExposure.TryChargeStarter(choiceContext, Owner.Creature, cardSource);
        if (ordinal > 0)
        {
            Flash();
            await OnStarterProc(choiceContext, ordinal, cardSource);
        }
    }

    /// <summary>Gancho para la Ancient (tercer proc del turno).</summary>
    protected virtual Task OnStarterProc(PlayerChoiceContext context, int ordinal, CardModel? source) =>
        Task.CompletedTask;
}

/// <summary>
/// Salida Original (「元の出力に戻りつつある」) — reemplazo Ancient de Orobas: lo mismo que el Reactor
/// y, al tercer proc del turno, +10 Estrellas de Crítico. Reinstala forma, contadores y motores
/// esenciales (contrato DECISIONS); hereda el flag <c>Transformed</c> vía el parche de reemplazo.
/// </summary>
public sealed class OriginalOutput : ManaReactorCore
{
    public const int StarsOnThirdProc = 10;

    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<ExposedPower>(),
        HoverTipFactory.FromPower<CritStarsPower>()
    ];
    public override RelicModel? GetUpgradeReplacement() => null;

    public override Task BeforeCombatStartLate() => InstallCombatSetup();

    protected override async Task OnStarterProc(PlayerChoiceContext context, int ordinal, CardModel? source)
    {
        if (ordinal != OlgaExposure.StarterCapPerTurn) return;
        await CritStars.Gain(context, Owner.Creature, StarsOnThirdProc, source);
    }
}

/// <summary>
/// Prueba de la Astrónoma de Antaño (いまは過ぎし星見の証, Bond CE No. 2401) — vínculo estándar del
/// roster: lifts de Vida máx./NP/Bloqueo inicial de la base, SIN multiplicador de daño (DECISIONS).
/// Capstone Nv10 «Pase Libre»: curá 10 al levantarte como Protectora (lo aplica el Alzarse, Lote 3).
/// </summary>
[Pool(typeof(Character.OlgaRelicPool))]
public sealed class ProofOfAStargazerNowPast : BondRelic
{
    public const int CapstoneHeal = 10;

    public override RelicRarity Rarity => RelicRarity.Starter;
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();
    protected override string PackedIconOutlinePath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();
    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    /// <summary>Capstone de Nivel 10 activo: lo consulta el Alzarse al transformarse.</summary>
    public bool FreePassActive => Level >= 10;
}

/// <summary>Registro de Trismegistus — almacén del nivel de NP y su piedad (dupes).</summary>
public sealed class TrismegistusLog : OlgaRelic, INpLevelStore
{
    public const string DupeOptionId = "UOLGA_DUPE";
    private int _npLevel = 1;
    private int _dupePity;

    public override RelicRarity Rarity => RelicRarity.Starter;
    public override bool ShowCounter => true;
    public override int DisplayAmount => NpLevel;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    [SavedProperty]
    public int NpLevel
    {
        get => _npLevel;
        set { AssertMutable(); _npLevel = value; InvokeDisplayAmountChanged(); }
    }

    [SavedProperty]
    public int DupePity
    {
        get => _dupePity;
        set { AssertMutable(); _dupePity = value; }
    }

    public override bool TryModifyCardRewardAlternatives(
        Player player, CardReward cardReward, List<CardRewardAlternative> alternatives) =>
        NpDupeAlternative.TryAdd(Owner, player, alternatives, DupeOptionId, OnDupeRoll);

    private async Task OnDupeRoll()
    {
        if (await NpLevels.TryRollDupeWithConsolation(Owner)) Flash();
    }
}

/// <summary>Grial Bajo Custodia (「厳重に保管しておきます」) — repara 単独顕現: el ILimitBreaker del roster.</summary>
public sealed class GrailUnderCustody : OlgaRelic, ILimitBreaker
{
    public override RelicRarity Rarity => RelicRarity.Event;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new MaxHpVar(15m)];
    public int ExtraBondLevels => 2;
    public int ExtraNpLevels => 1;

    public override async Task AfterObtained()
    {
        Flash();
        await CreatureCmd.GainMaxHp(Owner.Creature, DynamicVars.MaxHp.BaseValue);
    }
}

/// <summary>
/// Orobas reemplaza la starter por una instancia nueva de la Ancient: conservar el flag
/// <c>Transformed</c> igual que FGOCore conserva nivel de NP y piedad (patrón LindenLeaf).
/// </summary>
[HarmonyPatch(typeof(RelicCmd), nameof(RelicCmd.Replace))]
internal static class ManaReactorCoreReplacementStatePatch
{
    [HarmonyPrefix]
    private static void CaptureTransformed(RelicModel original, RelicModel replace, out (bool Transformed, OlgaAppendSnapshot Appends)? __state)
    {
        __state = original is ManaReactorCore source && replace is ManaReactorCore
            ? (source.Transformed, source.AppendSnapshot) : null;
    }

    [HarmonyPostfix]
    private static void RestoreTransformed(ref Task<RelicModel> __result, (bool Transformed, OlgaAppendSnapshot Appends)? __state)
    {
        if (__state is not { } state) return;
        __result = AwaitAndRestore(__result, state);
    }

    private static async Task<RelicModel> AwaitAndRestore(
        Task<RelicModel> replacementTask, (bool Transformed, OlgaAppendSnapshot Appends) state)
    {
        var replacement = await replacementTask;
        if (replacement is ManaReactorCore target)
        {
            target.Transformed = state.Transformed;
            target.AppendMask = state.Appends.Mask;
            target.AppendFreePoints = state.Appends.FreePoints;
            target.AppendUnlockPoints = state.Appends.UnlockPoints;
        }
        return replacement;
    }
}
