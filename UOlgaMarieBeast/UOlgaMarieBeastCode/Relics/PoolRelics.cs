using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Relics;

/// <summary>
/// Garantía de Cumplimiento (履約保証, parche 13 del balance): al convertir tu Carga NP en Autoridad,
/// ganás 5 de Bloqueo por carga (máx. 25). Suaviza el turno de la conversión sin subsidiar la banca.
/// </summary>
public sealed class PerformanceBond : OlgaRelic, IAuthorityListener
{
    public const int BlockPerCharge = 5;

    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Block", BlockPerCharge)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<AuthorityPower>()];

    public async Task AfterAuthorityOpened(
        PlayerChoiceContext context, Creature owner, int charges, int tier, CardModel? source)
    {
        if (owner != Owner.Creature || charges <= 0) return;
        Flash();
        await CreatureCmd.GainBlock(Owner.Creature, BlockPerCharge * charges, ValueProp.Move, null);
    }
}
