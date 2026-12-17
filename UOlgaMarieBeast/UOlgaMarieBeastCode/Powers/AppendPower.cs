using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Meta;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Relics;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// 追加技能 en combate. Contador = appends activos. Lee la máscara materializada en la starter (estado
/// de run, nunca el JSON durante el combate — acta §6.ii, co-op determinista). Efectos: crítico
/// +10/20 % (特攻技巧向上), +10/20 % contra Amenazas (対Pretender適性 re-tematizado) y 技能再装填 (la
/// primera conversión de cada combate deja +20/+50 NP). 魔力装填 lo aplica la starter al empezar el
/// combate y 追撃技巧向上 lo lee el Decreto.
/// </summary>
public sealed class AppendPower : OlgaPower, IResourcePower, IMeterConsumedListener, ICriticalDamageBonus
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    public static int MaskOf(Creature creature)
    {
        if (creature.Player?.Relics is not { } relics) return 0;
        for (var i = 0; i < relics.Count; i++)
            if (relics[i] is ManaReactorCore reactor) return Math.Max(0, reactor.AppendMask);
        return 0;
    }

    private int LevelOf(AppendKind kind) => OlgaAppends.Level(MaskOf(Owner), kind);

    public decimal CriticalMultiplierBonus(CardModel card) =>
        OlgaAppends.CriticalBonus(LevelOf(AppendKind.CriticalSkill));

    public override decimal ModifyDamageMultiplicativeFgo(
        Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack()) return 1m;
        var factor = 1m;
        // El crítico se compone dentro del resolver de FGOCore: ×1.6/×1.7 exacto en ambas ramas,
        // también en preview. No multiplicar por 1.7/1.5 aquí: su decimal periódico pierde daño.
        if (target != null && target.HasPower<ThreatToHumanityPower>())
            factor *= OlgaAppends.AntiThreatMultiplier(LevelOf(AppendKind.AntiThreat));
        return factor;
    }

    public async Task AfterMeterConsumed(PlayerChoiceContext context, Creature owner, int tier, CardModel? source)
    {
        if (owner != Owner || source is not ConversionCard) return;
        var np = OlgaAppends.SkillReloadNp(LevelOf(AppendKind.SkillReload));
        if (np <= 0) return;
        if (FgoCombatState.GetCombat(owner, OlgaCombatBits.AppendReloadFired) == 1) return;
        await FgoCombatState.SetCombat(context, owner, OlgaCombatBits.AppendReloadFired, 1, source);
        Flash();
        await NpCharge.Gain(context, owner, np, source);
    }
}
