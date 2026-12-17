global using FgoCombatState = FGOCore.FGOCoreCode.ServantCombatState<
    OberonPretender.OberonPretenderCode.Character.Oberon,
    OberonPretender.OberonPretenderCode.Powers.BorrowedTurnStatePower,
    OberonPretender.OberonPretenderCode.Powers.BorrowedCombatStatePower>;

namespace OberonPretender.OberonPretenderCode.Powers;

public sealed class BorrowedTurnStatePower : FgoTurnStateMarker;
public sealed class BorrowedCombatStatePower : FgoCombatStateMarker;
