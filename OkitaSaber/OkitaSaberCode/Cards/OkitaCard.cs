using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using OkitaSaber.OkitaSaberCode.Character;
using OkitaSaber.OkitaSaberCode.Extensions;

namespace OkitaSaber.OkitaSaberCode.Cards;

[Pool(typeof(OkitaCardPool))]
public abstract class OkitaCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();

    // Each draw effect reserves its own two-bit field before payment or draw hooks can play another copy.
    protected async Task<bool> TryUseTurnDraw(PlayerChoiceContext context, int turnStateOffset)
    {
        var owner = Owner.Creature;
        var uses = FgoCombatState.GetTurn(owner, turnStateOffset, width: 2);
        if (uses >= 2) return false;
        await FgoCombatState.SetTurn(context, owner, turnStateOffset, uses + 1, this, width: 2);
        return true;
    }
}
