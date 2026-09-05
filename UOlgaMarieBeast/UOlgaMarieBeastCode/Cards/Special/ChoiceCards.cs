using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;

/// <summary>
/// Cartas-opción de los selectores del kit (paquete de diversión P1 y P5). Patrón verificado
/// <c>AstolfoRider/.../Cards/Special/CapriceChoices.cs</c> (a su vez el <c>ChooseHeaven/Chest/Feet</c>
/// de Kagetora): <see cref="CardRarity.Event"/> 0⚡ sin efecto propio, creadas con
/// <c>CombatState.CreateCard</c> y mostradas por <c>CardSelectCmd.FromChooseACardScreen</c>
/// (verificado en <c>sts2.dll</c>: <c>(PlayerChoiceContext, IReadOnlyList&lt;CardModel&gt;, Player,
/// bool canSkip)</c>, tope de 3 cartas). Quien abre el selector lee el TIPO de la carta devuelta.
///
/// No se draftean (rareza Event) y no necesitan retrato: <see cref="OlgaCard"/> cae al fallback
/// <c>res://FGOCore/images/card_portraits/card.png</c>.
/// </summary>
public abstract class OlgaChoiceCard() : OlgaCard(0, CardType.Skill, CardRarity.Event, TargetType.None)
{
    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) => Task.CompletedTask;
}

/// <summary>Decreto firmado como gasto: el total va a daño (P1).</summary>
public sealed class DecreeDamageChoice() : OlgaChoiceCard;

/// <summary>Decreto firmado como reserva: el MISMO total va a Bloqueo (P1).</summary>
public sealed class DecreeBlockChoice() : OlgaChoiceCard;

/// <summary>Cálculo Correcto: todo el Bloqueo, nada de Carga (P5).</summary>
public sealed class CalculationBlockChoice() : OlgaChoiceCard;

/// <summary>Cálculo Correcto: Bloqueo reducido y Carga NP — «dejá pasar uno» (P5).</summary>
public sealed class CalculationChargeChoice() : OlgaChoiceCard;
