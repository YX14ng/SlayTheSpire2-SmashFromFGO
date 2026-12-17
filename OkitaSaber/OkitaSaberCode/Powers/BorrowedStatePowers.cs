global using FgoCombatState = FGOCore.FGOCoreCode.ServantCombatState<
    OkitaSaber.OkitaSaberCode.Character.Okita,
    OkitaSaber.OkitaSaberCode.Powers.BorrowedTurnStatePower,
    OkitaSaber.OkitaSaberCode.Powers.BorrowedCombatStatePower>;

namespace OkitaSaber.OkitaSaberCode.Powers;

public sealed class BorrowedTurnStatePower : FgoTurnStateMarker;
public sealed class BorrowedCombatStatePower : FgoCombatStateMarker;
