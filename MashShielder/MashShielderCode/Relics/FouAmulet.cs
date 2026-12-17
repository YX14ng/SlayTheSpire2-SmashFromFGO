using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace MashShielder.MashShielderCode.Relics;

/// <summary>
/// Amuleto de Fou — once per combat, the first lethal blow leaves you at 1 HP.
/// Fou never runs out of miracles for Mash.
/// </summary>
public sealed class FouAmulet : MashShielderRelic, IAfterOstyLate
{
    public override RelicRarity Rarity => RelicRarity.Rare;

#if STS2_BETA
    public decimal ModifyHpLostAfterOstyLate(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
#else
    public override decimal ModifyHpLostAfterOstyLate(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
#endif
    {
        if (target != Owner.Creature || FgoCombatState.GetCombat(target, 0) != 0) return amount;

        var hp = target.CurrentHp;
        if (hp <= 0 || amount < hp) return amount;

        return hp - 1;
    }

    public override async Task AfterModifyingHpLostAfterOsty()
    {
        await FgoCombatState.SetCombat(new BlockingPlayerChoiceContext(), Owner.Creature, 0, 1);
        Flash();
    }
}
