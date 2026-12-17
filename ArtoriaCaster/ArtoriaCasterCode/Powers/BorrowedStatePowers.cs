global using FgoCombatState = FGOCore.FGOCoreCode.ServantCombatState<
    ArtoriaCaster.ArtoriaCasterCode.Character.ArtoriaCaster,
    ArtoriaCaster.ArtoriaCasterCode.Powers.BorrowedTurnStatePower,
    ArtoriaCaster.ArtoriaCasterCode.Powers.BorrowedCombatStatePower>;

namespace ArtoriaCaster.ArtoriaCasterCode.Powers;

public sealed class BorrowedTurnStatePower : FgoTurnStateMarker;
public sealed class BorrowedCombatStatePower : FgoCombatStateMarker;
