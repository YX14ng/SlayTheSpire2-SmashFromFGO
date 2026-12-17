using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode;

/// <summary>
/// Keywords custom de U-Olga (BaseLib <see cref="CustomEnumAttribute"/>: el valor del enum se genera
/// al iniciar y la loc vive en <c>localization/&lt;lang&gt;/card_keywords.json</c> con el prefijo del
/// mod — <c>UOLGAMARIEBEAST-MAL.title/.description</c>). Existen para colgar el TOOLTIP de las
/// palabras que las cartas ya imprimen con glow (§15 #4, #5, #6, #9 y #10: «siempre con glow Y
/// tooltip»); no se declaran en <c>CanonicalKeywords</c>, así que no cambian el comportamiento ni la
/// línea de keywords impresa de ninguna carta. Patrón <c>MashKeywords</c>.
/// </summary>
public static class OlgaKeywords
{
    /// <summary>*Mal — el marcador de los Poderes de la Bestia (interfaz <c>IMalPower</c>).</summary>
    [CustomEnum]
    public static CardKeyword Mal;

    /// <summary>*Protectora — la Forma 3 y todos los riders «como Protectora».</summary>
    [CustomEnum]
    public static CardKeyword Protectora;

    /// <summary>*Decreto — el token de la Autoridad, con sus tres candados.</summary>
    [CustomEnum]
    public static CardKeyword Decreto;

    /// <summary>*atributo *Humano — enemigos de sala común (FGOCore no trae loc de atributos).</summary>
    [CustomEnum]
    public static CardKeyword AtributoHumano;

    /// <summary>*atributo *Estrella — enemigos de otros mods.</summary>
    [CustomEnum]
    public static CardKeyword AtributoEstrella;
}
