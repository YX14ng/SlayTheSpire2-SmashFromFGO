using FGOCore.FGOCoreCode.Ritsu;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace FGOCore.FGOCoreCode.Np;

/// <summary>A card whose effects generate, spend or interact with NP, including Noble Phantasms.
/// Random card offers and transformations require a recipient registered for NP.</summary>
public interface INpDependentCard;

/// <summary>A card that must pay a minimum amount of NP for each resolution, including replays.</summary>
public interface INpChargeCard : INpDependentCard
{
    int MinimumCharge { get; }
}

public static class NpCardEligibility
{
    public static bool CanReceive(Player player, CardModel card) =>
        card is not INpDependentCard || FgoSecondaryResources.SupportsNp(player.Character);

    public static IEnumerable<CardModel> ForRecipient(Player player, IEnumerable<CardModel> cards) =>
        FgoSecondaryResources.SupportsNp(player.Character)
            ? cards
            : cards.Where(static card => card is not INpDependentCard);
}
