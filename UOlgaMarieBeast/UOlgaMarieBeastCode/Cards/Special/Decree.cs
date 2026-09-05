using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Meta;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;

/// <summary>
/// Decreto (決裁) — el token único de la Autoridad. **Habilidad** (no Ataque) que inflige daño en
/// <c>OnPlay</c>, patrón vanilla <c>CaptureSpirit</c>: por TIPO no critica ni consume Crítico Listo,
/// no dispara riders de «jugaste un Ataque», no es <c>ICommandTyped</c> y no genera Carga NP —
/// los tres candados del acta §2 salen gratis (parche impl. 1). Daño = <see cref="BaseDamage"/>
/// (horneado al manifestarse: 10 + Carga consumida ÷ 10, tope 30) + bonos aditivos con tope +15
/// (Autoridad Delegada, Anexo Pendiente, Fuerza), computados ACÁ (parche impl. 2) y con
/// <c>ValueProp.Unpowered</c> para que el motor no re-sume la Fuerza. El Bloqueo enemigo sí aplica.
/// 0⚡, Retener + Agotar; al cerrarse la ventana los no jugados se agotan solos.
/// </summary>
public abstract class DecreeCard(TargetType target) : OlgaCard(0, CardType.Skill, CardRarity.Event, target)
{
    public const int FlatBase = 10;
    public const int DamageCap = 30;
    public const int BonusCap = 15;

    public static int BaseDamage(int tier) => Math.Min(DamageCap, FlatBase + Math.Max(0, tier) / 10);

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(FlatBase, ValueProp.Unpowered | ValueProp.Move), new DynamicVar("BonusCap", BonusCap)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<AuthorityPower>()];

    /// <summary>Hornea la magnitud del Decreto con la Carga NP consumida al convertir.</summary>
    public void Bake(int tier) => DynamicVars.Damage.BaseValue = BaseDamage(tier);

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

    protected decimal TotalDamage() => DynamicVars.Damage.BaseValue + BonusDamage() + AppendBonus();

    protected async Task HitAsync(PlayerChoiceContext context, Creature target, decimal amount, CardPlay cardPlay)
    {
        if (target.IsDead) return;
        VfxCmd.PlayOnCreatureCenter(target, "vfx/vfx_dramatic_stab");
        await CreatureCmdCompatibility.Damage(
            context, target, amount, ValueProp.Unpowered | ValueProp.Move, Owner.Creature, this, cardPlay);
    }

    /// <summary>Riders posteriores al Decreto: Anexo consumido, estrellas de Autoridad Delegada mejorada.</summary>
    protected async Task AfterDecree(PlayerChoiceContext context)
    {
        var creature = Owner.Creature;
        if (creature.GetPower<PendingAnnexPower>() is { } annex) await PowerCmd.Remove(annex);
        if (creature.GetPower<DelegatedAuthorityPower>() is { GrantsStars: true })
            await CritStars.Gain(context, creature, DelegatedAuthorityPower.StarsOnDecree, this);
    }
}

/// <summary>Decreto a un solo enemigo (Formas 1-2).</summary>
public sealed class Decree() : DecreeCard(TargetType.AnyEnemy)
{
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await HitAsync(context, cardPlay.Target, TotalDamage(), cardPlay);
        await AfterDecree(context);
    }
}

/// <summary>
/// Decreto en área (アルテミット・Ｕ, Forma 3): golpea a TODOS los enemigos con la mitad del daño cada
/// uno; entero si el enemigo es único (ley del acta §2).
/// </summary>
public sealed class AreaDecree() : DecreeCard(TargetType.AllEnemies)
{
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var state = Owner.Creature.CombatState;
        if (state == null) return;
        var targets = state.HittableEnemies.Where(enemy => !enemy.IsDead).ToList();
        var total = TotalDamage();
        var each = targets.Count > 1 ? Math.Floor(total / 2m) : total;
        foreach (var target in targets)
        {
            await HitAsync(context, target, each, cardPlay);
        }
        await AfterDecree(context);
    }
}
