namespace ArtoriaCaster.ArtoriaCasterCode.Cards;

/// <summary>
/// Marker for Castoria's NP cards (the cards that consume the whole gauge via
/// FGOCore's ConsumeAllForNpCard). Used by relics like Programa del ServantFes.
/// </summary>
public interface IArtoriaNpCard : INpDependentCard
{
}
