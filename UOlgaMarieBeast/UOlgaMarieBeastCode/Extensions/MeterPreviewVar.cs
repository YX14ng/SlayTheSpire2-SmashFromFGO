using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

/// <summary>
/// Variable de carta que se recalcula sola contra el medidor vivo (P4: «que la carta diga lo que
/// compra»). <c>DynamicVar.UpdateCardPreview</c> es <c>public virtual</c> y <c>PreviewValue</c> es
/// justo lo que imprime el formateador <c>diff</c> del motor
/// (<c>HighlightDifferencesFormatter</c> → <c>DynamicVar.ToHighlightedString</c>, verificado en
/// <c>sts2.dll</c>), así que el número sigue a la Carga NP sin tocar <c>BaseValue</c> ni hooks
/// globales de daño.
///
/// Lectura PURA y con el gotcha del modelo canónico resuelto: <c>CardModel.Owner</c> llama a
/// <c>AssertMutable()</c>, así que fuera de combate se muestra el último valor horneado
/// (<see cref="Bake"/> al manifestar) en vez de tocar <c>Owner</c>.
/// </summary>
public sealed class MeterPreviewVar(string name, Func<Creature, int> read, int fallback = 0) : DynamicVar(name, fallback)
{
    public override void UpdateCardPreview(
        CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        var creature = card.IsMutable ? card.Owner?.Creature : null;
        PreviewValue = creature == null ? BaseValue : read(creature);
    }

    /// <summary>Hornea el valor de ahora: el número ya sale bien en el primer frame de la carta.</summary>
    public void Bake(Creature creature) => BaseValue = read(creature);
}
