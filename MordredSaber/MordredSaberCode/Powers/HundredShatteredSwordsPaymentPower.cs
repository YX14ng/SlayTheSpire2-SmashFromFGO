using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MordredSaber.MordredSaberCode.Cards.Rare;
using MordredSaber.MordredSaberCode.Extensions;

namespace MordredSaber.MordredSaberCode.Powers;

/// <summary>
/// Records the stars already paid for this card's critical before OnPlay. Hundred Shattered
/// Swords installs this observer when entering combat, including on other characters. The
/// transient receipt belongs to one CardPlay, so Replay cannot reuse a previous payment.
/// </summary>
public sealed class HundredShatteredSwordsPaymentPower : MordredPower, IResourcePower,
    ICriticalConsumedListener
{
    private CardPlay? _criticalPlay;
    private int _starsSpent;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;
    protected override bool IsVisibleInternal => false;

    public override string CustomPackedIconPath => "red_lightning_channel_power.png".PowerImagePath();
    public override string CustomBigIconPath => "red_lightning_channel_power.png".BigPowerImagePath();

    internal int StarsSpentFor(CardPlay cardPlay) =>
        _criticalPlay == cardPlay ? _starsSpent : 0;

    public Task AfterCriticalConsumed(PlayerChoiceContext context, CriticalHit critical)
    {
        if (critical.Owner != Owner || critical.Card is not HundredShatteredSwords)
            return Task.CompletedTask;

        _criticalPlay = critical.CardPlay;
        // Ready pays for the critical itself; it does not pay the card's separate star cost.
        _starsSpent = critical.Source == CriticalSource.Stars ? Math.Max(0, critical.StarsSpent) : 0;
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (_criticalPlay == cardPlay)
        {
            _criticalPlay = null;
            _starsSpent = 0;
        }
        return Task.CompletedTask;
    }
}
