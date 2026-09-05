using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Rare;

/// <summary>Autoridad Delegada — Poder: tus Decretos pegan +!Bonus!. Mejora: y al jugar un Decreto, +10★.</summary>
public sealed class DelegatedAuthority() : OlgaCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DelegatedAuthorityPower>("Bonus", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<DelegatedAuthorityPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DelegatedAuthorityPower>(
            context, Owner.Creature, DynamicVars["Bonus"].BaseValue, Owner.Creature, this);
        if (IsUpgraded && Owner.Creature.GetPower<DelegatedAuthorityPower>() is { } power)
            power.GrantsStars = true;
    }

    // La mejora sólo agrega el rider de estrellas (texto +…+ de SimpleLoc); se lee IsUpgraded al jugar.
    protected override void OnUpgrade() { }
}
