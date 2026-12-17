using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

/// <summary>Powers y reliquias que reaccionan a que el medidor entero se consumió (NP o conversión).</summary>
public interface IMeterConsumedListener
{
    Task AfterMeterConsumed(PlayerChoiceContext context, Creature owner, int tier, CardModel? source);
}

/// <summary>
/// Único punto por el que pasan los DOS consumos del medidor de U-Olga (Planet Olga Marie y la
/// conversión en Autoridad): marca el bit de combate «ya consumió» (para el append 技能再装填 y las
/// reliquias que se apagan solas) y avisa a los listeners (Reactor de Emergencia, etc.).
/// </summary>
public static class OlgaMeter
{
    /// <summary>Presupuesto efectivo del próximo consumo Event, sin gastar preparaciones de OC.</summary>
    public static int PreviewTier(Creature owner) =>
        Math.Max(NpCharge.Current(owner), NpChargePower.ManifestThreshold)
        + owner.GetPowerAmount<OverchargeBlessingPower>() * OverchargeBlessingPower.TierPerStack
        + Listeners.PowersOf<INpOverchargePreparation>(owner).Sum(preparation => preparation.ExtraTier);

    public static bool ConsumedThisCombat(Creature owner) =>
        FgoCombatState.GetCombat(owner, OlgaCombatBits.MeterConsumed) == 1;

    public static async Task AfterConsumed(
        PlayerChoiceContext context, Creature owner, int tier, CardModel? source)
    {
        var first = !ConsumedThisCombat(owner);
        if (first) await FgoCombatState.SetCombat(context, owner, OlgaCombatBits.MeterConsumed, 1, source);
        await Listeners.ForEachListener<IMeterConsumedListener>(
            owner, listener => listener.AfterMeterConsumed(context, owner, tier, source));
    }
}
