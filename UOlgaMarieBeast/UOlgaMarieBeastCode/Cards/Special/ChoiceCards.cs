using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;

/// <summary>
/// Cartas-opción de los selectores del kit (paquete de diversión P1 y P5). Patrón verificado
/// <c>AstolfoRider/.../Cards/Special/CapriceChoices.cs</c> (a su vez el <c>ChooseHeaven/Chest/Feet</c>
/// de Kagetora): <see cref="CardRarity.Event"/> 0⚡ sin efecto propio, creadas con
/// <c>CombatState.CreateCard</c> y mostradas por <c>CardSelectCmd.FromChooseACardScreen</c>
/// (verificado en <c>sts2.dll</c>: <c>(PlayerChoiceContext, IReadOnlyList&lt;CardModel&gt;, Player,
/// bool canSkip)</c>, tope de 3 cartas). Quien abre el selector lee el TIPO de la carta devuelta.
///
/// No se draftean (rareza Event). Cada opción tiene retrato oficial propio en el inventario de arte.
/// </summary>
public abstract class OlgaChoiceCard() : OlgaCard(0, CardType.Skill, CardRarity.Event, TargetType.None)
{
    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) => Task.CompletedTask;
}

/// <summary>Decreto firmado como gasto: el total va a daño (P1).</summary>
public sealed class DecreeDamageChoice() : OlgaChoiceCard
{
    private IReadOnlyList<(string Target, decimal Damage)> _targets = [];

    public void Bake(IReadOnlyList<(string Target, decimal Damage)> targets)
    {
        AssertMutable();
        _targets = targets.ToArray();
    }

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        description.Add("TargetDamage", string.Join("\n", _targets.Select(target =>
        {
            var line = new LocString("cards", Id.Entry + ".targetDamage");
            line.Add("Target", target.Target);
            line.Add("Damage", target.Damage);
            return line.GetFormattedText();
        })));
    }
}

/// <summary>Decreto firmado como reserva: el MISMO total va a Bloqueo (P1).</summary>
public sealed class DecreeBlockChoice() : OlgaChoiceCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("PreviewBlock", 0)];

    public void Bake(decimal block)
    {
        AssertMutable();
        DynamicVars["PreviewBlock"].BaseValue = block;
    }
}

/// <summary>Decreto firmado como refuerzo: Fuerza y Destreza fijas hasta terminar el combate.</summary>
public sealed class DecreeBuffChoice() : OlgaChoiceCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Buff", DecreeCard.ReinforcementAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<DexterityPower>()];
}

/// <summary>Cálculo Correcto: todo el Bloqueo, nada de Carga (P5).</summary>
public sealed class CalculationBlockChoice() : OlgaChoiceCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("PreviewBlock", 0)];

    public void Bake(decimal block)
    {
        AssertMutable();
        DynamicVars["PreviewBlock"].BaseValue = block;
    }
}

/// <summary>Cálculo Correcto: Bloqueo reducido y Carga NP — «dejá pasar uno» (P5).</summary>
public sealed class CalculationChargeChoice() : OlgaChoiceCard, INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("PreviewBlock", 0), new DynamicVar("NpCharge", 0)];

    public void Bake(decimal block, int npCharge)
    {
        AssertMutable();
        DynamicVars["PreviewBlock"].BaseValue = block;
        DynamicVars["NpCharge"].BaseValue = npCharge;
    }
}

/// <summary>
/// Previews puros con la carta y la ejecución originales. Las opciones guardan el resultado como
/// variables ordinarias: BlockVar/DamageVar aplicarían otra vez los modificadores al dibujarlas.
/// </summary>
internal static class OlgaChoicePreview
{
    private const ValueProp DamageProps = ValueProp.Unpowered | ValueProp.Move;

    public static decimal Block(CardModel source, CardPlay play, decimal amount) =>
        Math.Floor(Hook.ModifyBlock(source.CombatState!, source.Owner.Creature, amount,
            ValueProp.Move, source, play, out _));

    private delegate decimal MainDamage(IRunState run, ICombatState? combat, Creature? target,
        Creature? dealer, decimal amount, ValueProp props, CardModel? source,
        ModifyDamageHookType hookType, CardPreviewMode mode, out IEnumerable<AbstractModel> modifiers);

    private delegate decimal BetaDamage(IRunState run, ICombatState? combat, Creature? target,
        Creature? dealer, decimal amount, ValueProp props, CardModel? source, CardPlay? play,
        ModifyDamageHookType hookType, CardPreviewMode mode, out IEnumerable<AbstractModel> modifiers);

    private static readonly Func<CardModel, CardPlay, Creature, decimal, decimal> DamageInvoker =
        CreateDamageInvoker();

    public static decimal Damage(CardModel source, CardPlay play, Creature target, decimal amount) =>
        Math.Floor(Math.Max(0m, DamageInvoker(source, play, target, amount)));

    private static Func<CardModel, CardPlay, Creature, decimal, decimal> CreateDamageInvoker()
    {
        // Resolución por firma real, también para DLL MAIN cargada en BETA. No basta un #if.
        Type[] prefix = [typeof(IRunState), typeof(ICombatState), typeof(Creature), typeof(Creature),
            typeof(decimal), typeof(ValueProp), typeof(CardModel)];
        Type[] suffix = [typeof(ModifyDamageHookType), typeof(CardPreviewMode),
            typeof(IEnumerable<AbstractModel>).MakeByRefType()];
        var beta = typeof(Hook).GetMethod(nameof(Hook.ModifyDamage), [.. prefix, typeof(CardPlay), .. suffix]);
        if (beta != null)
        {
            var invoke = beta.CreateDelegate<BetaDamage>();
            return (source, play, target, amount) => invoke(source.Owner.RunState, source.CombatState,
                target, source.Owner.Creature, amount, DamageProps, source, play,
                ModifyDamageHookType.All, CardPreviewMode.None, out _);
        }

        var main = typeof(Hook).GetMethod(nameof(Hook.ModifyDamage), [.. prefix, .. suffix])
            ?? throw new MissingMethodException(typeof(Hook).FullName, nameof(Hook.ModifyDamage));
        var mainInvoke = main.CreateDelegate<MainDamage>();
        return (source, play, target, amount) => mainInvoke(source.Owner.RunState, source.CombatState,
            target, source.Owner.Creature, amount, DamageProps, source,
            ModifyDamageHookType.All, CardPreviewMode.None, out _);
    }
}
