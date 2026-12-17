using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Basic;

public sealed class Buster() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy, CommandType.Buster)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10m, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt").Execute(context);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

public sealed class Arts() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy, CommandType.Arts), INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6m, ValueProp.Move), new DynamicVar("NpCharge", 30)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [NpHoverTip];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

/// <summary>Quick básica: 6 de daño y +20 Estrellas propias (más las 10 del bonus de comando = 30;
/// patrón Kagetora, DESIGN-UOLGA §11.1).</summary>
public sealed class Quick() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy, CommandType.Quick)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6m, ValueProp.Move), new DynamicVar("Stars", 20)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [StarsHoverTip];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_starry_impact").Execute(context);
        await CritStars.Gain(context, Owner.Creature, DynamicVars["Stars"].IntValue, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["Stars"].UpgradeValueBy(10);
    }
}

public sealed class Defender() : OlgaCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5m, ValueProp.Move)];
    protected override Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay) =>
        CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);
}

/// <summary>
/// Grand Order (firma, 「セット、グランドオーダー」) — Ataque Arts: !D! de daño y +!NpCharge! Carga NP;
/// contra una Amenaza, +!ThreatNpCharge! en su lugar. Enseña a leer Amenazas desde el turno 1 y
/// trasciende con Archaic Tooth (contrato Ancient de DECISIONS).
/// </summary>
public sealed class GrandOrder() : OlgaCommandCard(
    1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy, CommandType.Arts),
    BaseLib.Abstracts.ITranscendenceCard, INpDependentCard
{
    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<Rare.DelegatedAuthority>();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move),
        new DynamicVar("NpCharge", 20),
        new DynamicVar("ThreatNpCharge", 40)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [NpHoverTip, HoverTipFactory.FromPower<ThreatToHumanityPower>()];
    protected override bool ShouldGlowGoldInternal => ThreatPresent;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var threat = IsThreat(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash").Execute(context);
        var np = threat ? DynamicVars["ThreatNpCharge"].IntValue : DynamicVars["NpCharge"].IntValue;
        await NpCharge.Gain(context, Owner.Creature, np, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["NpCharge"].UpgradeValueBy(10);
        DynamicVars["ThreatNpCharge"].UpgradeValueBy(10);
    }
}

/// <summary>
/// Cálculo Correcto (「この計算でいいはず」) — la tesis del personaje en una común del mazo inicial.
///
/// **P5 (2026-09-05): la carta contiene su tesis.** En vez de leerse como un Defend malo, ahora
/// ELEGÍS: !B! de Bloqueo, o !SplitBlock! de Bloqueo y +!NpCharge! de Carga NP. El dial «dejar
/// pasar uno» que el jugador descubría solo en la sala 2 está en la mano desde el turno 1 con las
/// dos mitades visibles: 5 tapa el primer golpe entero y no cobra; 2 lo deja pasar y el Reactor
/// cobra. Mismo selector que el Decreto (<see cref="Special.OlgaChoiceCard"/> +
/// <c>CardSelectCmd.FromChooseACardScreen</c>).
/// </summary>
public sealed class TheCalculationChecksOut() : OlgaCard(
    1, CardType.Skill, CardRarity.Basic, TargetType.Self), INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(5m, ValueProp.Move),
        new DynamicVar("SplitBlock", 2),
        new DynamicVar("NpCharge", 20)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [NpHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (await ChooseChargeAsync(context, cardPlay))
        {
            await CreatureCmd.GainBlock(
                Owner.Creature, DynamicVars["SplitBlock"].BaseValue, ValueProp.Move, cardPlay);
            await NpCharge.Gain(context, Owner.Creature, DynamicVars["NpCharge"].IntValue, this);
            return;
        }
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    /// <summary>Devuelve <c>true</c> si firmó la mitad mixta: Bloqueo reducido + Carga NP.</summary>
    internal IReadOnlyList<CardModel> CreateChoices(CardPlay cardPlay)
    {
        var state = Owner.Creature.CombatState;
        if (state == null) return [];
        var block = state.CreateCard<Special.CalculationBlockChoice>(Owner);
        var charge = state.CreateCard<Special.CalculationChargeChoice>(Owner);
        block.Bake(Special.OlgaChoicePreview.Block(this, cardPlay, DynamicVars.Block.BaseValue));
        charge.Bake(Special.OlgaChoicePreview.Block(this, cardPlay, DynamicVars["SplitBlock"].BaseValue),
            DynamicVars["NpCharge"].IntValue);
        return [block, charge];
    }

    private async Task<bool> ChooseChargeAsync(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var options = CreateChoices(cardPlay);
        if (options.Count == 0) return false;
        return await CardSelectCmd.FromChooseACardScreen(context, options, Owner, false)
            is Special.CalculationChargeChoice;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
        DynamicVars["SplitBlock"].UpgradeValueBy(2m);
        DynamicVars["NpCharge"].UpgradeValueBy(10m);
    }
}
