using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace OberonPretender.OberonPretenderCode.Powers;

/// <summary>
/// Alas del Ensueno (Wings of Reverie) -- DESIGN-OBERON 6.4. Cuando jugas un Noble Phantasm: +<see cref="Stars"/> Estrellas y roba 1 (los finishers realimentan
/// la economia). El up sube las Estrellas (la carta fija el campo).
/// </summary>
public sealed class WingsOfReveriePower : OberonPower
{
    public int Stars = 20;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (NpCharge.WasPlayCancelled(cardPlay)) return;
        if (cardPlay.Card is not ICommandTyped { IsNoblePhantasm: true } || cardPlay.Card.Owner?.Creature != Owner || Owner.Player == null) return;
        Flash();
        await CritStars.Gain(context, Owner, Stars, null);
        await CardPileCmd.Draw(context, 1, Owner.Player);
    }
}
