using AstolfoRider.AstolfoRiderCode.Character;
using AstolfoRider.AstolfoRiderCode.Extensions;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace AstolfoRider.AstolfoRiderCode.Cards;

[Pool(typeof(AstolfoCardPool))]
public abstract class AstolfoCard(
    int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
}

public abstract class AstolfoCommandCard(
    int cost, CardType type, CardRarity rarity, TargetType target, CommandType commandType) :
    AstolfoCard(cost, type, rarity, target), ICommandTyped
{
    [SavedProperty]
    public CommandType CommandType { get; protected set; } = commandType;
    public virtual bool IsNoblePhantasm => false;
    public virtual int DamagePortions => 1;
    internal decimal CapriceDamageBonusTotal { get; set; }
    internal decimal ExternalDamageBonusTotal { get; set; }
    protected decimal WithCapriceDamage(decimal amount, int portions = 1) =>
        amount + (CapriceDamageBonusTotal + ExternalDamageBonusTotal) / Math.Max(1, portions);
    protected bool CanFulfillCaprice =>
        Owner?.Creature != null && Caprice.Caprices.CanFulfill(Owner.Creature, CommandType);
    protected override bool ShouldGlowGoldInternal => !IsNoblePhantasm && CanFulfillCaprice;

    public void OverrideCommandType(CommandType type) => CommandType = type;
}
