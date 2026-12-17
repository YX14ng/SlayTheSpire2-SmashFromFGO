using FGOCore.FGOCoreCode.Invincible;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Relics;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Threats;

/// <summary>
/// La transformación (acta §3 + panel): al levantarse tras morir a manos de una Amenaza, U-Olga entra
/// en la Forma 3 (permanente), paga −10 de Vida máxima (permanente), pierde los poderes *Mal en juego,
/// y 逆光 la cubre: 1 Invencible, +30 Carga NP y Buster +2 por impacto durante 3 turnos. El flag
/// <c>Transformed</c> vive en la starter para reinstalar la forma en cada combate siguiente.
/// </summary>
public static class Guardian
{
    public const int MaxHpCost = 10;
    public const int BacklightNp = 30;
    public const int BacklightTurns = 3;

    /// <summary>
    /// Carga con la que se hornea el Decreto de emergencia del Alzarse (P2): 100 = 20 de daño en
    /// área (mitad por objetivo, entero si el enemigo es único) o 20 de Bloqueo con la elección de
    /// P1. Es el Extra Attack en área de 人理の防人.
    /// </summary>
    public const int EmergencyDecreeTier = 100;

    internal static int MaxHpAfterRise(Creature owner) => Math.Max(1, owner.MaxHp - MaxHpCost);

    public static async Task Rise(PlayerChoiceContext context, Creature owner, CardModel? source)
    {
        await FormSwitch.Enter<GuardianFormPower>(context, owner, null);
        // LoseMaxHp inflige primero la pérdida de Vida actual y limita la máxima después. Acotar
        // el costo antes de llamarlo evita una muerte intermedia cuando quedan <=10 de máxima.
        var maxHpCost = Math.Max(0, owner.MaxHp - MaxHpAfterRise(owner));
        await FGOCore.FGOCoreCode.Compatibility.CreatureCmdCompatibility.LoseMaxHp(context, owner, maxHpCost);

        foreach (var mal in owner.GetPowerInstances<PowerModel>().Where(power => power is IMalPower).ToList())
        {
            await PowerCmd.Remove(mal);
        }

        await Invincible.Grant(context, owner, 1, source);
        await NpCharge.Gain(context, owner, BacklightNp, source);
        await PowerCmd.Apply<BacklightPower>(context, owner, BacklightTurns, owner, source);
        await DeliverEmergencyDecree(owner);

        var relics = owner.Player?.Relics;
        if (relics == null) return;
        foreach (var relic in relics)
        {
            if (relic is ManaReactorCore core) core.Transformed = true;
            if (relic is ProofOfAStargazerNowPast { FreePassActive: true })
                await CreatureCmd.Heal(owner, ProofOfAStargazerNowPast.CapstoneHeal);
        }
    }

    /// <summary>
    /// P2: al levantarte llega a la mano UN <see cref="AreaDecree"/> horneado a Carga 100, tengas o
    /// no Autoridad. **No pasa por <c>Authority</c>**: no abre ventana, no consume cargas y no marca
    /// <c>DecreeDelivered</c>, así que el candado «1 token por turno» del acta §2 queda intacto y el
    /// Decreto de la ventana, si la hay, igual llega. Sólo si queda algún enemigo vivo.
    /// </summary>
    private static async Task DeliverEmergencyDecree(Creature owner)
    {
        if (owner.Player is not { } player || owner.CombatState is not { } state) return;
        if (state.HittableEnemies.Count == 0) return;

        var decree = state.CreateCard<AreaDecree>(player);
        decree.Bake(EmergencyDecreeTier);
        decree.FromEmergency = true;
        await ManifestCards.ManifestToHand(owner, decree);
    }
}
