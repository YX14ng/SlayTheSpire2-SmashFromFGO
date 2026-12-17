using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace FGOCore.FGOCoreCode.Compatibility;

/// <summary>Stable Task-returning entry point for character assemblies.</summary>
public static class CardCmdCompatibility
{
    public static bool SupportsExhaustResult => true;

    public static Task Exhaust(PlayerChoiceContext choiceContext, CardModel card,
        bool causedByEthereal = false, bool skipVisuals = false) =>
        CardCmd.Exhaust(choiceContext, card, causedByEthereal, skipVisuals);
}
