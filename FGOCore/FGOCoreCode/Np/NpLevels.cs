using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Entities.Players;

namespace FGOCore.FGOCoreCode.Np;

/// <summary>
/// FGO dupe mechanic: the character's NP level (1-5) boosts their Noble Phantasm
/// cards' power. Dupes are rolled by giving up card rewards (see the character's
/// <see cref="INpLevelStore"/> relic). Tuned to not be tedious: 50% base chance,
/// +25% per consecutive failed roll (pity), reset on success.
/// <see cref="ILimitBreaker"/> relics (Holy Grail) raise the level cap.
/// </summary>
public static class NpLevels
{
    public const int BaseMaxLevel = 5;

    /// <summary>+15% NP card power per level above 1.</summary>
    public const decimal BonusPerLevel = 0.15m;

    private const int BaseChancePercent = 50;
    private const int PityChancePercent = 25;

    /// <summary>Gold awarded after the first consecutive miss.</summary>
    private const int ConsolationGold = 30;

    /// <summary>Sharp awarded after the second miss if no card can be upgraded.</summary>
    private const int ConsolationSharpAmount = 1;

    public static INpLevelStore? Store(Player player)
    {
        foreach (var relic in player.Relics)
        {
            if (relic is INpLevelStore store) return store;
        }
        return null;
    }

    public static int Get(Player? player)
    {
        if (player == null) return 1;
        return Math.Max(1, Store(player)?.NpLevel ?? 1);
    }

    public static int MaxLevel(Player player)
    {
        var max = BaseMaxLevel;
        foreach (var relic in player.Relics)
        {
            if (relic is ILimitBreaker breaker) max += breaker.ExtraNpLevels;
        }
        return max;
    }

    public static bool CanLevelUp(Player player) => UpgradableStore(player) is not null;

    private static INpLevelStore? UpgradableStore(Player player)
    {
        var store = Store(player);
        return store != null && store.NpLevel < MaxLevel(player) ? store : null;
    }

    public static decimal Factor(Player? player) => 1m + BonusPerLevel * (Get(player) - 1);

    /// <summary>Scale an NP card's main amount by the owner's NP level.</summary>
    public static decimal Scale(Player? player, decimal amount) => Math.Round(amount * Factor(player));

    /// <summary>Roll the gacha. True = dupe obtained (level up, pity reset).</summary>
    public static bool TryRollDupe(Player player)
    {
        var store = UpgradableStore(player);
        return store != null && RollDupe(player, store);
    }

    private static bool RollDupe(Player player, INpLevelStore store)
    {
        var chance = BaseChancePercent + PityChancePercent * store.DupePity;
        // MP: rodá con el RNG per-player de recompensas, NO con RunState.Rng.CombatCardGeneration.
        // Este roll corre en TODOS los clientes, no solo en el del dueño: RewardsSet.Offer genera las
        // recompensas de cada jugador en todas las máquinas, y en CardReward.OnSelect el cliente
        // remoto recibe la elección por WaitForRemoteChoice y después ejecuta el mismo
        // OnSelect() -> OnDupeRoll, sin gate de LocalContext.IsMe. Por eso hay que usar un stream
        // per-player (PlayerRng.Rewards), que avanza idéntico en todos los clientes y no participa
        // de la simulación sincronizada; CombatCardGeneration es COMPARTIDO y se consume dentro del
        // combate, así que avanzarlo acá desfasaría su contador -> divergent states.
        // COROLARIO para quien toque esto: `store.NpLevel++` muta el relic en todos los clientes.
        // Si algún día el roll se mueve a un camino realmente local (callback de UI gateado por
        // LocalContext.IsMe), la mutación tiene que sincronizarse a mano o los factores de Scale
        // divergen entre clientes y la run se aborta por StateDivergenceMessage.
        if (player.PlayerRng.Rewards.NextInt(100) < chance)
        {
            store.NpLevel++;
            store.DupePity = 0;
            return true;
        }
        store.DupePity++;
        return false;
    }

    /// <summary>
    /// Igual que <see cref="TryRollDupe"/> pero, en la rama de fallo, entrega un premio de
    /// consolación que escala con la piedad acumulada (estilo el mod Miyabi). El dupe seguido
    /// vale algo aunque no salga; la piedad ya sube la próxima probabilidad además del consuelo.
    /// Devuelve true = dupe obtenido (sin consolación: ganaste el premio gordo).
    /// </summary>
    public static async Task<bool> TryRollDupeWithConsolation(Player player)
    {
        var store = UpgradableStore(player);
        if (store == null) return false;
        if (RollDupe(player, store)) return true;
        await GrantConsolation(player, store.DupePity);
        return false;
    }

    // Roll odds are 50%, 75%, then 100%. Only the first two rolls can miss.
    private static async Task GrantConsolation(Player player, int pity)
    {
        if (pity <= 1)
        {
            await PlayerCmd.GainGold(ConsolationGold, player);
            return;
        }

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.UpgradeSelectionPrompt, 1);
        var selected = await CardSelectCmd.FromDeckForUpgrade(player, prefs);
        var card = selected.FirstOrDefault();
        if (card != null)
        {
            CardCmd.Upgrade(card);
            return;
        }

        var sharp = ModelDb.Enchantment<Sharp>();
        var enchantPrefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
        foreach (var enchantCard in await CardSelectCmd.FromDeckForEnchantment(player, sharp, ConsolationSharpAmount, enchantPrefs))
        {
            CardCmd.Enchant(sharp.ToMutable(), enchantCard, ConsolationSharpAmount);
            CardCmd.Preview(enchantCard);
        }
    }
}
