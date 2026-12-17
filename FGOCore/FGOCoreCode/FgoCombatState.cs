using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization;
using FGOCore.FGOCoreCode.Cleanse;

namespace FGOCore.FGOCoreCode;

/// <summary>Persistent bit field for effects that reset when the owner takes a turn.</summary>
public abstract class FgoTurnStateMarker : FgoCombatStateMarker
{
    protected override string StateLocEntry => ModelDb.GetId<FgoTurnStatePower>().Entry;

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner) && Amount != 1m)
            await PowerCmd.ModifyAmount(
                context, this, 1m - Amount, Owner, null, silent: true);
    }
}

/// <summary>Power-backed state included in combat snapshots and multiplayer checksums.</summary>
public abstract class FgoCombatStateMarker : FGOCorePower, IResourcePower
{
    protected virtual string StateLocEntry => ModelDb.GetId<FgoCombatStatePower>().Entry;
    public override LocString Title => new("powers", StateLocEntry + ".title");
    public override LocString Description => new("powers", StateLocEntry + ".description");
    protected override string SmartDescriptionLocKey => StateLocEntry + ".smartDescription";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;
    protected override bool IsVisibleInternal => false;
}

// Keep the original model IDs and amounts for the character's own effects in existing saves.
public sealed class FgoTurnStatePower : FgoTurnStateMarker;
public sealed class FgoCombatStatePower : FgoCombatStateMarker;

/// <summary>
/// Stores a card's upgraded bonus in its own native power amount. The visible power's amount
/// remains available for stacks, and distinct bonuses can coexist on the same creature.
/// </summary>
public abstract class FgoPowerMagnitude : FGOCorePower, IResourcePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;
    protected override bool IsVisibleInternal => false;

    public static Task Set<T>(PlayerChoiceContext context, Creature owner, int amount, CardModel source)
        where T : FgoPowerMagnitude
    {
        var power = owner.GetPower<T>();
        return power == null
            ? PowerCmd.Apply<T>(context, owner, amount, owner, source, silent: true)
            : PowerCmd.ModifyAmount(context, power, amount - power.Amount, owner, source, silent: true);
    }
}

/// <summary>
/// Serializable combat-state slots for character mechanics. Fields are non-overlapping bit ranges
/// selected by each character mod, all of which must fit within bits 0..28 (see TotalBits).
/// Values are committed through PowerCmd so they participate in combat snapshots and multiplayer
/// checksums.
/// </summary>
public static class FgoCombatState
{
    public static int GetTurn(Creature owner, int offset, int width = 1) =>
        Get<FgoTurnStatePower>(owner, offset, width);

    public static int GetCombat(Creature owner, int offset, int width = 1) =>
        Get<FgoCombatStatePower>(owner, offset, width);

    public static Task SetTurn(
        PlayerChoiceContext context, Creature owner, int offset, int value,
        CardModel? source = null, int width = 1) =>
        Set<FgoTurnStatePower>(context, owner, offset, width, value, source);

    public static Task SetCombat(
        PlayerChoiceContext context, Creature owner, int offset, int value,
        CardModel? source = null, int width = 1) =>
        Set<FgoCombatStatePower>(context, owner, offset, width, value, source);

    public static Task<int> IncrementTurn(
        PlayerChoiceContext context, Creature owner, int offset, int maximum,
        CardModel? source = null, int width = 1)
        => Increment<FgoTurnStatePower>(context, owner, offset, maximum, source, width);

    public static Task<int> IncrementCombat(
        PlayerChoiceContext context, Creature owner, int offset, int maximum,
        CardModel? source = null, int width = 1)
        => Increment<FgoCombatStatePower>(context, owner, offset, maximum, source, width);

    internal static async Task<int> Increment<TPower>(
        PlayerChoiceContext context, Creature owner, int offset, int maximum, CardModel? source, int width)
        where TPower : PowerModel
    {
        var next = Math.Min(maximum, Get<TPower>(owner, offset, width) + 1);
        await Set<TPower>(context, owner, offset, width, next, source);
        return next;
    }

    internal static int Get<TPower>(Creature owner, int offset, int width)
        where TPower : PowerModel
    {
        ValidateField(offset, width);
        var encoded = owner.GetPower<TPower>()?.Amount ?? 1m;
        var state = Math.Max(0L, (long)encoded - 1L);
        var mask = (1L << width) - 1L;
        return (int)((state >> offset) & mask);
    }

    internal static async Task Set<TPower>(
        PlayerChoiceContext context, Creature owner, int offset, int width, int value,
        CardModel? source)
        where TPower : PowerModel
    {
        ValidateField(offset, width);
        var valueMask = (1L << width) - 1L;
        if (value < 0 || value > valueMask)
            throw new ArgumentOutOfRangeException(nameof(value));

        var power = owner.GetPower<TPower>();
        var state = Math.Max(0L, (long)(power?.Amount ?? 1m) - 1L);
        var fieldMask = valueMask << offset;
        var nextState = (state & ~fieldMask) | ((long)value << offset);
        var desired = nextState + 1m;
        if (power == null)
        {
            if (value == 0) return;
            await PowerCmd.Apply<TPower>(context, owner, desired, owner, source, silent: true);
        }
        else if (power.Amount != desired)
        {
            await PowerCmd.ModifyAmount(
                context, power, desired - power.Amount, owner, source, silent: true);
        }
    }

    // Techo REAL de la clase. El estado vive en PowerModel.Amount, y todo camino de commit termina
    // en PowerModel.SetAmount, que CLAMPEA en silencio: `Math.Clamp(amount, -999999999, 999999999)`
    // (PowerModel.cs:545, idéntico en MAIN y BETA). Pasarse no tira: deja el Amount pegado al tope
    // y todos los campos leen basura por el resto del combate. Como lo commiteado es state+1, el
    // estado entero tiene que entrar bajo ese clamp: 29 bits (máx 536.870.911, commit 536.870.912)
    // entran; 30 no (commit 1.073.741.824 > 999.999.999). El bit más alto que usan los 12 mods hoy
    // es el 13, así que sobra margen.
    private const int TotalBits = 29;

    private static void ValidateField(int offset, int width)
    {
        // `offset > TotalBits - width` y no `offset + width > TotalBits`: la suma desborda con
        // widths absurdos y se saltearía la guarda entera.
        if (offset < 0 || width < 1 || width > TotalBits || offset > TotalBits - width)
            throw new ArgumentOutOfRangeException(nameof(offset));
    }
}

/// <summary>
/// A servant uses the original fields on its own character. On a different character its
/// effects share that servant's dedicated marker, so card pools can mix without overlapping.
/// </summary>
public static class ServantCombatState<TCharacter, TTurn, TCombat>
    where TCharacter : CharacterModel
    where TTurn : FgoTurnStateMarker
    where TCombat : FgoCombatStateMarker
{
    public static int GetTurn(Creature owner, int offset, int width = 1) =>
        owner.Player?.Character is TCharacter
            ? FgoCombatState.GetTurn(owner, offset, width)
            : FgoCombatState.Get<TTurn>(owner, offset, width);

    public static int GetCombat(Creature owner, int offset, int width = 1) =>
        owner.Player?.Character is TCharacter
            ? FgoCombatState.GetCombat(owner, offset, width)
            : FgoCombatState.Get<TCombat>(owner, offset, width);

    public static Task SetTurn(PlayerChoiceContext context, Creature owner, int offset, int value,
        CardModel? source = null, int width = 1) =>
        owner.Player?.Character is TCharacter
            ? FgoCombatState.SetTurn(context, owner, offset, value, source, width)
            : FgoCombatState.Set<TTurn>(context, owner, offset, width, value, source);

    public static Task SetCombat(PlayerChoiceContext context, Creature owner, int offset, int value,
        CardModel? source = null, int width = 1) =>
        owner.Player?.Character is TCharacter
            ? FgoCombatState.SetCombat(context, owner, offset, value, source, width)
            : FgoCombatState.Set<TCombat>(context, owner, offset, width, value, source);

    public static Task<int> IncrementTurn(PlayerChoiceContext context, Creature owner, int offset, int maximum,
        CardModel? source = null, int width = 1) =>
        owner.Player?.Character is TCharacter
            ? FgoCombatState.IncrementTurn(context, owner, offset, maximum, source, width)
            : FgoCombatState.Increment<TTurn>(context, owner, offset, maximum, source, width);

    public static Task<int> IncrementCombat(PlayerChoiceContext context, Creature owner, int offset, int maximum,
        CardModel? source = null, int width = 1) =>
        owner.Player?.Character is TCharacter
            ? FgoCombatState.IncrementCombat(context, owner, offset, maximum, source, width)
            : FgoCombatState.Increment<TCombat>(context, owner, offset, maximum, source, width);
}
