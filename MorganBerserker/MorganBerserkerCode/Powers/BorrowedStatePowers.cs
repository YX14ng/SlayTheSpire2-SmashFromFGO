global using FgoCombatState = FGOCore.FGOCoreCode.ServantCombatState<
    MorganBerserker.MorganBerserkerCode.Character.MorganBerserker,
    MorganBerserker.MorganBerserkerCode.Powers.BorrowedTurnStatePower,
    MorganBerserker.MorganBerserkerCode.Powers.BorrowedCombatStatePower>;

namespace MorganBerserker.MorganBerserkerCode.Powers;

public sealed class BorrowedTurnStatePower : FgoTurnStateMarker;
public sealed class BorrowedCombatStatePower : FgoCombatStateMarker;
