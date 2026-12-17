using MegaCrit.Sts2.Core.Models;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Basic;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Common;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Rare;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Uncommon;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Compatibility;

/// <summary>
/// Audited inputs to OnPlay and its powers, not a discovery rule for arbitrary DynamicVars.
/// Card Upgrader saves keys and synchronizes attribute indexes. Profiles have an explicit order;
/// retired keys are handled separately and never become new roulette choices.
/// Native damage/block/heal keys stay native for its exceptional traits and existing saves.
/// </summary>
internal static class CardUpgraderProfiles
{
    internal sealed record Stat(string Variable, string Family, string Label,
        int Step = 1, int Minimum = 0, int Maximum = 999999999, bool Decrease = false,
        bool Native = false)
    {
        internal string Key(Type cardType) => (Decrease ? "vardown:" : "var:") +
            (Native ? Variable : $"UOlgaMarieBeast.{cardType.Name}.{Variable}");

        internal int Available(CardModel card) => !card.DynamicVars.TryGetValue(Variable, out var value)
            ? 0 : Decrease ? Math.Max(0, value.IntValue - Minimum)
            : value.BaseValue <= 0 ? 0 : Math.Max(0, Maximum - value.IntValue);
    }

    internal sealed record Profile(Type CardType, int Hits, Stat[] Stats);
    internal sealed record Attribute(Profile Profile, Stat Stat);
    internal sealed record Migration(Type CardType, string Source, string Destination);

    private static readonly Stat Damage = new("Damage", "damage", "DAMAGE", Native: true);
    private static readonly Stat Block = new("Block", "block", "BLOCK", Native: true);
    private static readonly Stat Np = Resource("NpCharge", "NP", 300);
    private static readonly Stat Stars = Resource("Stars", "STARS", 100);
    private static readonly Stat Cards = new("Cards", "draw", "DRAW", Maximum: 10);
    private static Stat Resource(string variable, string label, int max) =>
        new(variable, "resource", label, Step: 10, Maximum: max);
    private static Stat Cost(string variable, string label) =>
        new(variable, "drawback", label, Step: 10, Minimum: 10, Decrease: true);
    private static Stat BonusDamage(string variable, string label) => new(variable, "damage", label);
    private static Stat BonusBlock(string variable, string label) => new(variable, "block", label);
    private static Profile P<T>(params Stat[] stats) where T : CardModel => new(typeof(T), 1, stats);
    private static Profile Hits<T>(int hits, params Stat[] stats) where T : CardModel => new(typeof(T), hits, stats);

    internal static readonly IReadOnlyDictionary<Type, Profile> All = new Profile[]
    {
        P<Buster>(Damage), P<Arts>(Damage, Np), P<Quick>(Damage, Stars), P<Defender>(Block),
        P<GrandOrder>(Damage, Np, Resource("ThreatNpCharge", "THREAT_NP", 300)),
        P<TheCalculationChecksOut>(Block, BonusBlock("SplitBlock", "SPLIT_BLOCK"), Np),

        P<OlgaGazer>(Damage, Np),
        P<ThisIsHowIUseMyStar>(Damage, Stars, Resource("ExposedStars", "EXPOSED_STARS", 100)),
        P<MinorMandate>(Cost("StarCost", "STAR_COST"), Np),
        P<DamageReport>(Cost("NpCost", "NP_COST"), Stars),
        P<AuxiliaryBudget>(Np, Cards), P<DefenseAppropriation>(Block, Np), P<GrudgingGuard>(Block, Np),
        P<NotBadNotBad>(Damage, Stars), Hits<OlgaCutter>(2, Damage, Stars), P<PlasmaShower>(Damage, Np),
        // Discard is an informational constant; the selection always discards exactly one card.
        P<FlashAudit>(Cards, Stars), P<UrgentPaperwork>(Np), P<StarsAreComingOut>(Stars),
        P<GotTheMedal>(Damage, Np), P<MarineSatellite>(Damage, Stars),
        P<DontMove>(Damage, Np, new("Weak", "power", "WEAK", Maximum: 10, Native: true)),
        P<ContainmentLine>(Block, Stars), P<FundReallocation>(Cost("StarCost", "STAR_COST"), Cards),
        P<BunkerHorn>(Damage, BonusDamage("ThreatBonus", "THREAT_DAMAGE")), P<RadioTower>(Damage, Stars),

        P<UtterDisdain>(Np, Resource("PerExposure", "EXPOSURE_NP", 300)),
        P<NewRecord>(Np), P<StellarManipulation>(Np), // Threshold and upgraded Stars are constants.
        P<EmergencyProtocol>(BonusBlock("Block", "BLOCK")), P<ExclusionZone>(Stars),
        P<PresidentCannon>(Damage), Hits<DoubleSanction>(2, Damage, Np),
        P<FlareBurst>(Damage, BonusDamage("Bonus", "THREAT_DAMAGE")), P<MarineJudgment>(Damage, Stars),
        P<Nationalization>(Damage, Np, Stars), P<TotalRedistribution>(Np, Resource("PerExposure", "EXPOSURE_NP", 300)),
        P<SecondLine>(Block, BonusBlock("GuardianBlock", "NEXT_TURN_BLOCK")), P<PersonnelEvacuation>(Block),
        P<ChaldeaDirective>(Cards, Np), P<ConfiscationOrder>(Cards), // ChargeCost is constant in OnPlay.
        P<BattleReport>(Resource("PerExposure", "EXPOSURE_NP", 300), Stars),
        P<RegenerationBan>(Damage, new("Turns", "power", "HEAL_BLOCK_TURNS", Maximum: 5)),
        // Requisition's Energy follows its native upgrade, not a new roulette attribute.
        // Preserve the existing NP key/order so paid NP remains NP when rebuilding old saves.
        P<DirectorsOffice>(Block, Stars), P<OneTrillionth>(Damage, Np), P<Requisition>(Np), P<EvenMoreStars>(Stars),
        P<ReluctantBodyguard>(Block, Np),
        P<SentinelsPost>(BonusBlock("Block", "BLOCK"), BonusBlock("GuardianBlock", "GUARDIAN_BLOCK")),
        P<SurpriseInspection>(Damage, Cards), P<FiscalClose>(Np, Stars),
        P<DecreeAnnex>(BonusDamage("Bonus", "DECREE_DAMAGE"), Stars),
        P<KnowYourPlace>(new("Vulnerable", "power", "VULNERABLE", Maximum: 10, Native: true), Np),
        P<AimAndTakeDown>(new("CritReady", "power", "CRIT_READY", Maximum: 3), Stars),

        P<DelegatedAuthority>(new Stat("Bonus", "scaling", "DECREE_DAMAGE")),
        P<UnparalleledEx>(Stars), P<UltraManifestEx>(new("Turns", "power", "SEAL_TURNS", Maximum: 3), Np),
        P<RulerOfThisPlanet>(Stars), P<AllThatSavedUpMana>(Stars),
        // All three printed values are constants in FutileStrugglePower. Only energy is offered.
        P<FutileStruggle>(), P<StormBorderDefense>(Block, BonusBlock("GuardianBlock", "GUARDIAN_BLOCK")),
        P<SecuringMyPosition>(new("Buffer", "power", "BUFFER", Maximum: 3, Native: true), Np),
        P<NewAccessory>(Damage, BonusDamage("ThreatBonus", "THREAT_DAMAGE"), Np),
        P<PlanetaryAssimilation>(Damage, BonusDamage("ManBonus", "MAN_DAMAGE")),
        P<FullBudget>(Np, Resource("ThreatNp", "THREAT_NP", 300)),
        P<MorningBriefing>(new Stat("ExtraCards", "draw", "DRAW_PER_TURN", Maximum: 5)),
        P<DirectorsCustody>(Stars, BonusBlock("GuardBlock", "TRIGGER_BLOCK")),
        P<ThreeTwoOne>(new Stat("Turns", "drawback", "COUNTDOWN", Minimum: 1, Decrease: true)),
        P<ThroneOfBeastVii>(new Stat("EnergyGain", "energy", "ENERGY_PER_TURN", Maximum: 3)),
        P<SpeechTime>(Cards, Np),
        P<UltraBeast>(new("Bonus", "scaling", "DAMAGE_BONUS"), new("GuardianBonus", "scaling", "GUARDIAN_DAMAGE")),
        P<HeadOfHouseAnimusphere>(Np, new("BusterBonus", "scaling", "BUSTER_DAMAGE")),
        P<PaidLeave>(new("Heal", "resource", "HEAL", Native: true), Np), Hits<Ufo>(3, Damage, Stars)
    }.ToDictionary(profile => profile.CardType);

    // Old conditional NP investments remain NP; they must never become Weak stacks. Merge their
    // ledgers before reconstruction so new bets see the complete existing investment on one axis.
    internal static readonly Migration[] Migrations =
    [
        new(typeof(OlgaGazer), "var:UOlgaMarieBeast.OlgaGazer.ThreatNpCharge",
            "var:UOlgaMarieBeast.OlgaGazer.NpCharge"),
        new(typeof(DontMove), "var:UOlgaMarieBeast.DontMove.AttackNpCharge",
            "var:UOlgaMarieBeast.DontMove.NpCharge")
    ];

    internal const string LegacyCannonNp = "var:UOlgaMarieBeast.PresidentCannon.NpCharge";

    // No aliases for native stats: those keep the foreign mod's labels/families. Legacy aliases
    // resolve saved payments only; they are deliberately absent from Profile.Stats and Offered.
    internal static readonly IReadOnlyDictionary<string, Attribute> Aliases = BuildAliases();

    private static IReadOnlyDictionary<string, Attribute> BuildAliases()
    {
        var aliases = All.Values
            .SelectMany(p => p.Stats.Where(s => !s.Native).Select(s => new Attribute(p, s)))
            .ToDictionary(a => a.Stat.Key(a.Profile.CardType), StringComparer.Ordinal);
        foreach (var migration in Migrations) aliases.Add(migration.Source, aliases[migration.Destination]);
        aliases.Add(LegacyCannonNp, new Attribute(All[typeof(PresidentCannon)], Np));
        return aliases;
    }

    internal static bool IsRetired(CardModel card, string key) =>
        (card.GetType() == typeof(PresidentCannon) && key == LegacyCannonNp) ||
        Migrations.Any(m => m.CardType == card.GetType() && m.Source == key);

    internal static Stat? Find(CardModel card, string? key) => key != null && All.TryGetValue(card.GetType(), out var p)
        ? p.Stats.FirstOrDefault(s => s.Key(p.CardType) == key) : null;
}
