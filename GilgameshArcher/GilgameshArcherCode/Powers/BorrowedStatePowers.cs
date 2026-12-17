global using FgoCombatState = FGOCore.FGOCoreCode.ServantCombatState<
    GilgameshArcher.GilgameshArcherCode.Character.Gilgamesh,
    GilgameshArcher.GilgameshArcherCode.Powers.BorrowedTurnStatePower,
    GilgameshArcher.GilgameshArcherCode.Powers.BorrowedCombatStatePower>;

namespace GilgameshArcher.GilgameshArcherCode.Powers;

public sealed class BorrowedTurnStatePower : FgoTurnStateMarker;
public sealed class BorrowedCombatStatePower : FgoCombatStateMarker;
