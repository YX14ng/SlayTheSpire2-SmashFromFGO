using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ArtoriaCaster.ArtoriaCasterCode.Powers;
using ArtoriaCaster.ArtoriaCasterCode.Powers.Forms;

namespace ArtoriaCaster.ArtoriaCasterCode.Cards.Uncommon;

/// <summary>
/// Escapada de Verano — cambiá a tu forma opuesta; al FINAL del turno volvés a la
/// forma anterior (EscapadeReturnPower). Mejorada: al volver ganás 10 estrellas.
/// En Avalon, que es permanente, gana 10/20 estrellas inmediatamente.
/// </summary>
public sealed class SummerEscapade() : ArtoriaCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Stars", 0), new DynamicVar("AvalonStars", 10)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ProphecyCasterFormPower>(), HoverTipFactory.FromPower<SummerBerserkerFormPower>(), HoverTipFactory.FromPower<CriticalStarsPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Creature.HasPower<AvalonFormPower>())
        {
            await Stars.Gain(choiceContext, Owner.Creature, DynamicVars["AvalonStars"].IntValue, this);
            return;
        }

        var wasCaster = Owner.Creature.HasPower<ProphecyCasterFormPower>();
        if (wasCaster)
        {
            await FormSwitch.Enter<SummerBerserkerFormPower>(choiceContext, Owner.Creature, this);
        }
        else
        {
            await FormSwitch.Enter<ProphecyCasterFormPower>(choiceContext, Owner.Creature, this);
        }

        await PowerCmd.Apply<EscapadeReturnPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        var ret = Owner.Creature.GetPower<EscapadeReturnPower>();
        if (ret != null)
        {
            ret.ReturnToCaster = wasCaster;
            ret.StarsOnReturn = DynamicVars["Stars"].IntValue;
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Stars"].UpgradeValueBy(10m);
        DynamicVars["AvalonStars"].UpgradeValueBy(10m);
    }
}
