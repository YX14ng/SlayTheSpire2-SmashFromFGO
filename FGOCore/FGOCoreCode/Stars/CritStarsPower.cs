using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using FGOCore.FGOCoreCode.Cleanse;
using FGOCore.FGOCoreCode.Ritsu;

namespace FGOCore.FGOCoreCode.Stars;

/// <summary>Estrellas que puede gastar el dueño para que un ataque elegible haga un crítico.
/// <see cref="CritReadyPower"/> tiene prioridad sobre el gasto de estrellas.</summary>
public sealed class CritStarsPower : FGOCorePower, IResourcePower
{
    public const int Max = 100;

    /// <summary>Alias histórico del máximo del banco.</summary>
    public const int Threshold = Max;

    /// <summary>Coste en estrellas de un crítico.</summary>
    public const int CritCost = 50;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool ShouldScaleInMultiplayer => false;

    private bool _isClamping;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power != this || _isClamping) return;

        if (Amount > Max)
        {
            // try/finally: ModifyAmount awaitea AfterPowerAmountChanged sobre TODOS los modelos del
            // combate; si un listener de otro mod tira, el flag quedaría clavado en true y el tope
            // dejaría de aplicarse el resto del combate (ActionExecutor loguea y sigue, no aborta).
            _isClamping = true;
            try
            {
                await PowerCmd.ModifyAmount(choiceContext, this, Max - Amount, Owner, cardSource);
            }
            finally
            {
                _isClamping = false;
            }
        }

        await Criticals.EnsureInstalled(choiceContext, Owner);
    }
}

/// <summary>Helper de la economía de estrellas (espejo de NpCharge.Gain).</summary>
public static class CritStars
{
    public static int Of(Creature creature) => (int)creature.GetPowerAmount<CritStarsPower>();

    public static Task Gain(Creature creature, int amount, CardModel? source) =>
        Gain(new BlockingPlayerChoiceContext(), creature, amount, source);

    /// <summary>Context-preserving star change for card and hook resolution paths.</summary>
    public static async Task Gain(
        PlayerChoiceContext choiceContext, Creature creature, int amount, CardModel? source)
    {
        if (amount == 0) return;
        if (amount > 0)
        {
            var room = CritStarsPower.Max - Of(creature);
            if (room <= 0) return;
            await PowerCmd.Apply<CritStarsPower>(choiceContext, creature, Math.Min(amount, room), creature, source);
            await FgoSecondaryResources.SynchronizeStarsFromLegacy(creature, source);
            return;
        }
        var power = creature.GetPower<CritStarsPower>();
        if (power == null) return;
        await PowerCmd.ModifyAmount(choiceContext, power, Math.Max(amount, -power.Amount), creature, source);
        await FgoSecondaryResources.SynchronizeStarsFromLegacy(creature, source);
    }

    /// <summary>¿Puede pagar un coste de estrellas (conversores estilo 等价交换)?</summary>
    public static bool CanPay(Creature creature, int cost) => cost >= 0 && Of(creature) >= cost;

    /// <summary>Gasta exactamente el coste pedido. Devuelve false sin mutar si no alcanza.</summary>
    public static async Task<bool> Spend(
        PlayerChoiceContext choiceContext, Creature creature, int cost, CardModel? source)
    {
        if (cost < 0) return false;
        if (cost == 0) return true;
        var power = creature.GetPower<CritStarsPower>();
        if (power == null || power.Amount < cost) return false;
        await PowerCmd.ModifyAmount(choiceContext, power, -cost, creature, source);
        await FgoSecondaryResources.SynchronizeStarsFromLegacy(creature, source);
        return true;
    }
}
