using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FGOCore.FGOCoreCode.Compatibility;

public interface ILegacyDamageHooks
{
    decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource);
    decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource);
    decimal ModifyDamageCap(Creature? target, ValueProp props, Creature? dealer, CardModel? cardSource);
}

/// <summary>Damage hooks exposed to FGO models, including the execution context for real plays.</summary>
public interface IFgoDamageHooks
{
    decimal ModifyDamageAdditiveFgo(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay);

    decimal ModifyDamageMultiplicativeFgo(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay);

    decimal ModifyDamageCapFgo(Creature? target, ValueProp props, Creature? dealer, CardModel? cardSource,
        CardPlay? cardPlay);
}
