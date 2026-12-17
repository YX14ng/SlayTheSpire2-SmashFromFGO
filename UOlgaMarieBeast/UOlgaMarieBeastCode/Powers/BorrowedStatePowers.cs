global using FgoCombatState = FGOCore.FGOCoreCode.ServantCombatState<
    UOlgaMarieBeast.UOlgaMarieBeastCode.Character.Olga,
    UOlgaMarieBeast.UOlgaMarieBeastCode.Powers.BorrowedTurnStatePower,
    UOlgaMarieBeast.UOlgaMarieBeastCode.Powers.BorrowedCombatStatePower>;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

public sealed class BorrowedTurnStatePower : FgoTurnStateMarker;
public sealed class BorrowedCombatStatePower : FgoCombatStateMarker;
