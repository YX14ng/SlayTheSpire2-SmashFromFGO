global using FgoCombatState = FGOCore.FGOCoreCode.ServantCombatState<
    MashShielder.MashShielderCode.Character.MashShielder,
    MashShielder.MashShielderCode.Powers.BorrowedTurnStatePower,
    MashShielder.MashShielderCode.Powers.BorrowedCombatStatePower>;

namespace MashShielder.MashShielderCode.Powers;

public sealed class BorrowedTurnStatePower : FgoTurnStateMarker;
public sealed class BorrowedCombatStatePower : FgoCombatStateMarker;
