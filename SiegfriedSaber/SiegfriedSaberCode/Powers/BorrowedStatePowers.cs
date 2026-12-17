global using FgoCombatState = FGOCore.FGOCoreCode.ServantCombatState<
    SiegfriedSaber.SiegfriedSaberCode.Character.Siegfried,
    SiegfriedSaber.SiegfriedSaberCode.Powers.BorrowedTurnStatePower,
    SiegfriedSaber.SiegfriedSaberCode.Powers.BorrowedCombatStatePower>;

namespace SiegfriedSaber.SiegfriedSaberCode.Powers;

public sealed class BorrowedTurnStatePower : FgoTurnStateMarker;
public sealed class BorrowedCombatStatePower : FgoCombatStateMarker;
