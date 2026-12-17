using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MordredSaber.MordredSaberCode.Powers;
using MordredSaber.MordredSaberCode.Powers.Forms;

namespace MordredSaber.MordredSaberCode.Cards.Uncommon;

/// <summary>
/// Visita Relámpago: cambio temporal y retorno, con 10 estrellas al volver si está mejorada.
/// En Relámpago Carmesí, gana 4/6 Bloqueo en lugar de intentar salir de la forma permanente.
/// </summary>
public sealed class LightningVisit() : MordredCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Stars", 10), new BlockVar(4m, ValueProp.Move)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MaskedKnightFormPower>(), HoverTipFactory.FromPower<RebellionFormPower>(),
         HoverTipFactory.FromPower<CrimsonLightningFormPower>()];

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.HasPower<CrimsonLightningFormPower>() == true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Creature.HasPower<CrimsonLightningFormPower>())
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
            return;
        }

        var wasMasked = Forms.InMaskedForm(Owner.Creature);
        if (wasMasked)
        {
            await Forms.Enter<RebellionFormPower>(choiceContext, Owner.Creature, this);
        }
        else
        {
            await Forms.Enter<MaskedKnightFormPower>(choiceContext, Owner.Creature, this);
        }
        var ret = await PowerCmd.Apply<LightningVisitReturnPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        if (ret != null)
        {
            ret.ReturnToMasked = wasMasked;
            ret.StarsOnReturn = IsUpgraded ? DynamicVars["Stars"].IntValue : 0;
        }
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2m);
}
