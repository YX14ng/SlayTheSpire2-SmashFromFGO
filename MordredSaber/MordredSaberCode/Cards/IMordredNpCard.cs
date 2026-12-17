namespace MordredSaber.MordredSaberCode.Cards;

/// <summary>
/// Marcador de carta-NP de Mordred (Clarent Blood Arthur en sus variantes: el auto
/// «Desatado», el «Interludio» de clímax, la rara manual y el mini-NP). Las que consumen
/// TODO el medidor vía <c>NpCharge.ConsumeAllForNpCard</c>. Patrón ISiegfriedNpCard /
/// IMashNpCard / IArtoriaNpCard. Lo leen reliquias como «El Asiento Vacío de la Mesa
/// Redonda» (+20★ por carta NP jugada).
/// </summary>
public interface IMordredNpCard : INpDependentCard;
