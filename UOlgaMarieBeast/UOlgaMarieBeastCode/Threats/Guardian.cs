using FGOCore.FGOCoreCode.Invincible;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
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

    public static async Task Rise(PlayerChoiceContext context, Creature owner, CardModel? source)
    {
        await FormSwitch.Enter<GuardianFormPower>(context, owner, null);
        await CreatureCmd.LoseMaxHp(context, owner, MaxHpCost, isFromCard: false);

        foreach (var mal in owner.GetPowerInstances<PowerModel>().OfType<IMalPower>().OfType<PowerModel>().ToList())
        {
            await PowerCmd.Remove(mal);
        }

        await Invincible.Grant(context, owner, 1, source);
        await NpCharge.Gain(context, owner, BacklightNp, source);
        await PowerCmd.Apply<BacklightPower>(context, owner, BacklightTurns, owner, source);

        var relics = owner.Player?.Relics;
        if (relics == null) return;
        foreach (var relic in relics)
        {
            if (relic is ManaReactorCore core) core.Transformed = true;
            if (relic is ProofOfAStargazerNowPast { FreePassActive: true })
                await CreatureCmd.Heal(owner, ProofOfAStargazerNowPast.CapstoneHeal);
        }
    }
}
