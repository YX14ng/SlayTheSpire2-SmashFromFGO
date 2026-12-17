namespace SiegfriedSaber.SiegfriedSaberCode.Cards;

/// <summary>
/// Marcador de carta-NP de Siegfried (las que consumen todo el medidor vía ConsumeAllForNpCard).
/// Lo lee Das Rheingold para "la primera carta-NP del turno". Patrón IMashNpCard/IArtoriaNpCard.
/// </summary>
public interface ISiegfriedNpCard : INpDependentCard;
