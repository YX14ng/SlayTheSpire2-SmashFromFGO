using FGOCore.FGOCoreCode.Visuals;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using FGOCore.FGOCoreCode.CardTypes;
using OkitaSaber.OkitaSaberCode.Powers;

namespace OkitaSaber.OkitaSaberCode.Cards.Special;

/// <summary>
/// «Mumyou Sandanzuki: Desatado» (无明三段突·解放) — la carta-NP auto-manifestada GRATIS al cruzar
/// 100 NP (DESIGN-OKITA §5.5). 0⚡, Retain + Exhaust, consume TODA la Carga (mín. 100). 14 daño ×3 a
/// UN enemigo IGNORANDO Bloqueo (Unblockable); tras el daño, 2 Vulnerable. SOBRECARGA: +1/golpe por
/// cada 10 sobre 100 (a banco 300: 34×3 = 102 perforantes). Un *Crítico Listo en cola dobla el 1er
/// golpe (la cola de FGOCore lo aplica solo al 1er golpe de la carta). Escala +15%/nivel (NpLevels).
///
/// FIX HOMOGENEIZACIÓN (P1 Okita): el NP ahora LEE/GASTA el *Aliento — el recurso de firma de Okita —
/// para que su clímax sea SUYO, no el molde compartido del medidor. «Las tres estocadas simultáneas»
/// se vuelven CINCO con respiración plena:
///   - Si tenés ≥<see cref="BreathBoostCost"/> Aliento: gastás <see cref="BreathBoostCost"/> y sumás
///     <see cref="BoostHits"/> golpes (respiración plena → la cadena entera).
///   - Si NO podés pagarlo (Aliento bajo): disparás a 3 golpes pero TOSÉS (ganás 1 *Tos) — el cuerpo
///     paga el clímax. La decisión okita-específica: «¿respiro un turno más antes de desatar?».
///
/// MEJORADA (up): si tenés Crítico Listo lo consume y dobla el 1er golpe; Vulnerable sube a 3.
/// </summary>
public sealed class MumyouUnleashed() : OkitaCard(0, CardType.Attack, CardRarity.Event, TargetType.AnyEnemy), ICommandTyped, INoblePhantasmCritical, INpChargeCard
{
    public const int ChargeCost = 100;

    // TAREA D: tipo de NP del juego original (Mumyou Sandanzuki = Quick) → bonus de ulti del sistema de tipos.
    CommandType ICommandTyped.CommandType => CommandType.Quick;
    public bool IsNoblePhantasm => true;
    public const int BreathBoostCost = 4;   // Aliento gastado por la respiración plena
    public const int BoostHits = 2;         // golpes extra con respiración plena (3 -> 5)
    private const int BaseHits = 3;
    private const int OverchargePerTen = 1; // +1 daño por golpe por cada 10 sobre 100

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(14m, ValueProp.Move | ValueProp.Unblockable),
        new PowerVar<VulnerablePower>("Vulnerable", 2m),
        new DynamicVar("ChargeCost", ChargeCost),
        new DynamicVar("BreathCost", BreathBoostCost),
        new DynamicVar("BoostHits", BoostHits)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<NpChargePower>(),
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<CritReadyPower>(),
        HoverTipFactory.FromPower<AlientoPower>()
    ];

    int INpChargeCard.MinimumCharge => ChargeCost;
    protected override bool IsPlayable => NpCharge.CanPay(Owner.Creature, ChargeCost, this);

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        if (await NpCharge.TryConsumeForPlay(choiceContext, cardPlay, this) is not int tier) return;
        await NpCinematics.BeforeImpact(cardPlay.Player, MainFile.ResPath + "/cinematics/mumyou_sandanzuki.ogv");
        var perHit = (tier - ChargeCost) / 10 * OverchargePerTen;
        var perHitDamage = NpLevels.Scale(Owner, DynamicVars.Damage.BaseValue + perHit);

        // ANCLA AL ALIENTO (P1): respiración plena → cadena de 5; sin aire → 3 golpes y una Tos.
        var hits = BaseHits;
        if (Aliento.CanPay(Owner.Creature, BreathBoostCost))
        {
            // grantTosOnEmpty:false (audit 2026-07-04): con exactamente 4 de Aliento se pagaba el boost Y
            // ADEMAS caia la Tos del agotamiento — el texto es either/or (boost O Tos).
            await Aliento.Spend(choiceContext, Owner.Creature, BreathBoostCost, this, grantTosOnEmpty: false);
            hits += BoostHits;
        }
        else
        {
            // El cuerpo paga el clímax que el pulmón no banca.
            await Tos.ShuffleIntoDraw(choiceContext, Owner.Creature, this);
        }

        // Golpes perforantes (IGNORA Bloqueo = Unblockable). El ×2 de un Crítico Listo en cola aplica
        // al daño Unblockable (CritReadyPower no distingue — RhongomyniadReplica §). Daño directo con
        // ValueProp explícita (el builder fluido no expone Unblockable; patrón ConceptualRound).
        for (var i = 0; i < hits; i++)
        {
            if (cardPlay.Target.IsDead) break;
            VfxCmdCompatibility.PlayOnCreatureCenter(cardPlay.Target, "vfx/vfx_dramatic_stab");
            await CreatureCmdCompatibility.Damage(choiceContext, cardPlay.Target, perHitDamage,
                ValueProp.Move | ValueProp.Unblockable, Owner.Creature, this, cardPlay);
        }

        // Tras el daño: Vulnerable (potencia el resto del turno — fidelidad al OC real).
        if (!cardPlay.Target.IsDead)
        {
            await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, DynamicVars["Vulnerable"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);          // 14 -> 18
        DynamicVars["Vulnerable"].UpgradeValueBy(1m);    // 2 -> 3
    }
}
