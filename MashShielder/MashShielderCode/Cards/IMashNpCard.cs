namespace MashShielder.MashShielderCode.Cards;

/// <summary>
/// Marker for Mash's NP cards (the cards that consume the whole gauge via FGOCore's
/// ConsumeAllForNpCard): the manual rares (LordChaldeas, LordCamelot, BlackBarrelFullBurst,
/// RhongomyniadReplica) and the three auto-manifested Unleashed. Read by
/// PioneerOfTheStarsPower (+Estrellas de Crítico por cada carta NP jugada — rediseño v2).
/// Same pattern as ArtoriaCaster's IArtoriaNpCard.
/// </summary>
public interface IMashNpCard : INpDependentCard
{
}
