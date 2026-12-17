using BaseLib.Abstracts;
using BaseLib.Extensions;
using ShutenDouji.ShutenDoujiCode.Character;
using ShutenDouji.ShutenDoujiCode.Extensions;
using ShutenDouji.ShutenDoujiCode.Styles;

namespace ShutenDouji.ShutenDoujiCode.Cards;

[Pool(typeof(ShutenCardPool))]
public abstract class ShutenCard(
    int cost,
    CardType type,
    CardRarity rarity,
    TargetType target,
    ShutenStyle style) : CustomCardModel(cost, type, rarity, target), IShutenStyleCard
{
    public ShutenStyle Style { get; } = style;
    public virtual bool IsShutenNp => false;


    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();

    protected bool HasCross => StyleState.HasCross(Owner.Creature, Style);
}
