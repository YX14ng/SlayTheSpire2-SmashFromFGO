using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Meta;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;

/// <summary>
/// Decreto (決裁) — el token único de la Autoridad. **Habilidad** (no Ataque) que resuelve en
/// <c>OnPlay</c>, patrón vanilla <c>CaptureSpirit</c>: por TIPO no critica ni consume Crítico Listo,
/// no dispara riders de «jugaste un Ataque», no es <c>ICommandTyped</c> y no genera Carga NP —
/// los tres candados del acta §2 salen gratis (parche impl. 1).
///
/// Al jugarlo elegís entre firmar el presupuesto como gasto (daño), reserva (el mismo total
/// en Bloqueo) o refuerzo (2 Fuerza y 2 Destreza). Tres cartas-opción Event por
/// <c>CardSelectCmd.FromChooseACardScreen</c> (<see cref="OlgaChoiceCard"/>). Firmar Bloqueo muerde
/// al Reactor: si no te pegan, no cobrás — el dial de exposición pasa a la mano del jugador.
///
/// **P4 (UI):** el daño impreso es el TOTAL previsto, no la base. La magnitud vive en un
/// <see cref="CalculatedDamageVar"/> (patrón vanilla <c>PerfectedStrike</c>/<c>BodySlam</c>):
/// <c>CalculationBase</c> = base horneada al manifestar (10 + Carga consumida ÷ 10, tope 30),
/// <c>ExtraDamage</c> = 1 y el multiplicador = bonos con tope +15 + append 追撃技巧向上.
/// <c>ValueProp.Unpowered</c> sigue puesto para que el motor no re-sume la Fuerza (el mismo
/// <c>Hook.ModifyDamage</c> ya corría en preview con el <c>DamageVar</c> anterior: no cambia nada).
/// El Bloqueo enemigo sí aplica. 0⚡, Retener + Agotar; al cerrarse la ventana los no jugados se
/// agotan solos.
/// </summary>
public abstract class DecreeCard(TargetType target) : OlgaCard(0, CardType.Skill, CardRarity.Event, target)
{
    public const int FlatBase = 10;
    public const int DamageCap = 30;
    public const int BonusCap = 15;
    public const int ReinforcementAmount = 2;

    public static int BaseDamage(int tier) => Math.Min(DamageCap, FlatBase + Math.Max(0, tier) / 10);

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    /// <summary>
    /// Decreto de emergencia del Alzarse (P2): no nació de la Autoridad, así que <c>Authority.Close</c>
    /// y la re-conversión NO lo barren. Campo simple: el combate no se serializa (FINDINGS).
    /// </summary>
    public bool FromEmergency { get; set; }

    /// <summary>
    /// Reloj de la ventana que lo emitió. Sigue vivo aunque Autoridad pierda su última carga;
    /// re-convertir no renueva los Decretos ya entregados. Null = token ajeno a una ventana.
    /// </summary>
    public int? TurnsUntilExpiry { get; set; }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (FromEmergency || TurnsUntilExpiry is not { } turns ||
            !participants.Contains(Owner.Creature) || Owner.Creature.IsDead ||
            Pile?.Type is not (PileType.Hand or PileType.Draw or PileType.Discard)) return;

        if (turns <= 0)
            await CardCmdCompatibility.Exhaust(context, this, skipVisuals: true);
        else
            TurnsUntilExpiry = turns - 1;
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(FlatBase),
        new ExtraDamageVar(1m),
        new CalculatedDamageVar(ValueProp.Unpowered | ValueProp.Move)
            .WithMultiplier(static (card, target) => card is DecreeCard decree
                ? decree.TotalDamage(target) - decree.DynamicVars.CalculationBase.BaseValue
                : 0m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<AuthorityPower>(), HoverTipFactory.FromKeyword(OlgaKeywords.Decreto)];

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        var turns = TurnsUntilExpiry;
        var expiry = new LocString("cards", "UOLGAMARIEBEAST-UI.DECREE." + (turns > 0 ? "expiry" : "next"));
        expiry.Add("Turns", turns ?? 0);
        description.Add("Expiry", !FromEmergency && turns != null ? expiry.GetFormattedText() : "");
        description.Add("Buff", ReinforcementAmount);
    }

    /// <summary>
    /// Hornea la magnitud del Decreto con la Carga NP consumida al convertir. Se escriben las DOS
    /// variables: <c>CalculationBase</c> es el número real y <c>CalculatedDamage</c> es el que
    /// compara el resaltado (<c>ToHighlightedString</c> mide preview contra base), así que el total
    /// sólo sale en verde cuando de verdad hay bonos encima.
    /// </summary>
    public void Bake(int tier)
    {
        var baked = BaseDamage(tier);
        DynamicVars.CalculationBase.BaseValue = baked;
        DynamicVars.CalculatedDamage.BaseValue = baked;
    }

    /// <summary>Bonos aditivos que nombran al Decreto + Fuerza, con tope +15 (lectura pura).</summary>
    protected int BonusDamage()
    {
        var creature = Owner.Creature;
        var bonus = 0;
        bonus += (int)creature.GetPowerAmount<DelegatedAuthorityPower>();
        bonus += (int)creature.GetPowerAmount<PendingAnnexPower>();
        bonus += Math.Max(0, (int)creature.GetPowerAmount<StrengthPower>());
        return Math.Min(BonusCap, bonus);
    }

    /// <summary>追撃技巧向上: +3/+6 POR ENCIMA del tope +15 (acta §6).</summary>
    private int AppendBonus() =>
        OlgaAppends.ExtraAttackBonus(OlgaAppends.Level(AppendPower.MaskOf(Owner.Creature), AppendKind.ExtraAttack));

    /// <summary>
    /// Multiplicador del <see cref="CalculatedDamageVar"/>: todo lo que se suma a la base. El motor
    /// exige que el delegado sea estático y sólo lo llama con el combate en curso
    /// (<c>CalculatedVar.Calculate</c> devuelve 0 si <c>CombatState</c> es null), así que
    /// <c>Owner</c> nunca se toca sobre el modelo canónico.
    /// </summary>
    private int BonusPlusAppend() => BonusDamage() + AppendBonus();

    /// <summary>
    /// 対Pretender適性 computado ADENTRO de la carta (§17): el Decreto viaja
    /// <c>Unpowered</c> y el hook global del append gatea por <c>IsPoweredAttack()</c>, así que
    /// nunca lo vería. Sin objetivo (modo Bloqueo) no hay Amenaza que multiplicar.
    /// </summary>
    private decimal AntiThreat(Creature? target) =>
        target != null && target.HasPower<ThreatToHumanityPower>()
            ? OlgaAppends.AntiThreatMultiplier(
                OlgaAppends.Level(AppendPower.MaskOf(Owner.Creature), AppendKind.AntiThreat))
            : 1m;

    protected decimal TotalDamage(Creature? target = null) =>
        Math.Floor((DynamicVars.CalculationBase.BaseValue + BonusPlusAppend()) * AntiThreat(target));

    /// <summary>
    /// Opciones de gasto, defensa y refuerzo. El preview no aplica ni consume efectos.
    /// </summary>
    internal IReadOnlyList<CardModel> CreateChoices(CardPlay cardPlay)
    {
        var state = Owner.Creature.CombatState;
        if (state == null) return [];
        var damage = state.CreateCard<DecreeDamageChoice>(Owner);
        var block = state.CreateCard<DecreeBlockChoice>(Owner);
        var buff = state.CreateCard<DecreeBuffChoice>(Owner);
        IReadOnlyList<Creature> targets = this is AreaDecree
            ? state.HittableEnemies
            : cardPlay.Target is { } target ? [target] : [];
        var split = this is AreaDecree && targets.Count > 1;
        damage.Bake(targets.Select(target => (target.Name, target.IsDead ? 0m :
            OlgaChoicePreview.Damage(this, cardPlay, target,
                split ? Math.Floor(TotalDamage(target) / 2m) : TotalDamage(target)))).ToList());
        block.Bake(OlgaChoicePreview.Block(this, cardPlay, TotalDamage()));
        return [damage, block, buff];
    }

    protected async Task<CardModel?> ChooseModeAsync(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var options = CreateChoices(cardPlay);
        if (options.Count == 0) return null;
        return await CardSelectCmd.FromChooseACardScreen(context, options, Owner, false);
    }

    /// <summary>Inversión fija de combate: los bonos de daño, apéndices y NP no la multiplican.</summary>
    protected async Task SignAsReinforcement(PlayerChoiceContext context)
    {
        await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, ReinforcementAmount, Owner.Creature, this);
        await PowerCmd.Apply<DexterityPower>(context, Owner.Creature, ReinforcementAmount, Owner.Creature, this);
    }

    /// <summary>
    /// El mismo total, firmado como reserva (P1). Sin VFX propio: el Bloqueo del motor ya trae el
    /// suyo y ningún otro mod del repo pinta uno encima.
    /// </summary>
    protected Task SignAsBlock(decimal amount, CardPlay cardPlay) =>
        CreatureCmd.GainBlock(Owner.Creature, amount, ValueProp.Move, cardPlay);

    protected async Task HitAsync(PlayerChoiceContext context, Creature target, decimal amount, CardPlay cardPlay)
    {
        if (target.IsDead) return;
        VfxCmdCompatibility.PlayOnCreatureCenter(target, "vfx/vfx_dramatic_stab");
        await CreatureCmdCompatibility.Damage(
            context, target, amount, ValueProp.Unpowered | ValueProp.Move, Owner.Creature, this, cardPlay);
    }

    /// <summary>Refuerzo conserva el Anexo; toda firma activa Autoridad Delegada mejorada.</summary>
    protected async Task AfterDecree(PlayerChoiceContext context, bool consumeAnnex)
    {
        var creature = Owner.Creature;
        if (consumeAnnex && creature.GetPower<PendingAnnexPower>() is { } annex) await PowerCmd.Remove(annex);
        if (creature.GetPower<DelegatedAuthorityPower>() is { GrantsStars: true })
            await CritStars.Gain(context, creature, DelegatedAuthorityPower.StarsOnDecree, this);
    }
}

/// <summary>Decreto de las Formas 1-2: daño a uno, Bloqueo o refuerzo personal.</summary>
public sealed class Decree() : DecreeCard(TargetType.AnyEnemy)
{
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var choice = await ChooseModeAsync(context, cardPlay);
        if (choice is DecreeBuffChoice)
        {
            await SignAsReinforcement(context);
        }
        else if (choice is DecreeBlockChoice)
        {
            await SignAsBlock(TotalDamage(), cardPlay);
        }
        else if (cardPlay.Target is { } target)
        {
            await HitAsync(context, target, TotalDamage(target), cardPlay);
        }
        await AfterDecree(context, consumeAnnex: choice is not DecreeBuffChoice);
    }
}

/// <summary>
/// Decreto en área (アルテミット・Ｕ, Forma 3): golpea a TODOS los enemigos con la mitad del daño cada
/// uno; entero si el enemigo es único (ley del acta §2). En modo reserva el Bloqueo es ENTERO (P1).
/// </summary>
public sealed class AreaDecree() : DecreeCard(TargetType.AllEnemies)
{
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var state = Owner.Creature.CombatState;
        if (state == null) return;
        var choice = await ChooseModeAsync(context, cardPlay);
        if (choice is DecreeBuffChoice)
        {
            await SignAsReinforcement(context);
        }
        else if (choice is DecreeBlockChoice)
        {
            await SignAsBlock(TotalDamage(), cardPlay);
        }
        else
        {
            var targets = state.HittableEnemies;
            var split = targets.Count > 1;
            foreach (var target in targets)
            {
                // El append anti-Amenaza es POR objetivo: se resuelve adentro, con este objetivo.
                var total = TotalDamage(target);
                await HitAsync(context, target, split ? Math.Floor(total / 2m) : total, cardPlay);
            }
        }
        await AfterDecree(context, consumeAnnex: choice is not DecreeBuffChoice);
    }
}
