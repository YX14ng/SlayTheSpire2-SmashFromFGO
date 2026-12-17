global using FgoCombatState = FGOCore.FGOCoreCode.ServantCombatState<
    MordredSaber.MordredSaberCode.Character.Mordred,
    MordredSaber.MordredSaberCode.Powers.BorrowedTurnStatePower,
    MordredSaber.MordredSaberCode.Powers.BorrowedCombatStatePower>;

namespace MordredSaber.MordredSaberCode.Powers;

public sealed class BorrowedTurnStatePower : FgoTurnStateMarker;
public sealed class BorrowedCombatStatePower : FgoCombatStateMarker;
