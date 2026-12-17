using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FGOCore.FGOCoreCode.Compatibility;

public static class CreatureCmdCompatibility
{
    private static readonly Func<PlayerChoiceContext, Creature, decimal, CardModel?, Task> LoseMaxHpInvoker =
        CreateLoseMaxHpInvoker();

    /// <summary>Preserves card attribution on 0.113 and the legacy isFromCard contract.</summary>
    public static Task LoseMaxHp(PlayerChoiceContext context, Creature target, decimal amount,
        CardModel? source = null) => LoseMaxHpInvoker(context, target, amount, source);

    private static Func<PlayerChoiceContext, Creature, decimal, CardModel?, Task> CreateLoseMaxHpInvoker()
    {
        var current = typeof(CreatureCmd).GetMethod(nameof(CreatureCmd.LoseMaxHp),
            [typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(CardModel)]);
        if (current is not null)
            return current.CreateDelegate<Func<PlayerChoiceContext, Creature, decimal, CardModel?, Task>>();

        var previous = typeof(CreatureCmd).GetMethod(nameof(CreatureCmd.LoseMaxHp),
            [typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(bool)])
            ?? throw new MissingMethodException(typeof(CreatureCmd).FullName, nameof(CreatureCmd.LoseMaxHp));
        var legacy = previous.CreateDelegate<Func<PlayerChoiceContext, Creature, decimal, bool, Task>>();
        return (context, target, amount, source) => legacy(context, target, amount, source is not null);
    }

    /// <summary>True when the runtime forwards the current card execution into damage hooks.</summary>
    public static bool SupportsCardPlayDamageContext => true;

    public static AttackCommand FromCardFgoCompatibility(
        this AttackCommand command, CardModel card, CardPlay? cardPlay) =>
        command.FromCard(card, cardPlay);

    public static Task DamageFromCard(PlayerChoiceContext choiceContext, Creature target, decimal amount,
        ValueProp props, CardModel cardSource, CardPlay? cardPlay) =>
        CreatureCmd.Damage(choiceContext, target, amount, props, cardSource, cardPlay);

    public static Task Damage(PlayerChoiceContext choiceContext, Creature target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) =>
        CreatureCmd.Damage(choiceContext, target, amount, props, dealer, cardSource, cardPlay);

    public static Task LoseBlock(PlayerChoiceContext choiceContext, Creature target, decimal amount,
        Creature? remover = null) => CreatureCmd.LoseBlock(choiceContext, target, amount, remover);

    /// <summary>Compatibility overload for callers that have no multiplayer choice context.</summary>
    public static Task LoseBlock(Creature target, decimal amount, Creature? remover = null) =>
        LoseBlock(new BlockingPlayerChoiceContext(), target, amount, remover);
}
