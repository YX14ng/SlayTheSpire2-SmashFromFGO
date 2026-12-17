using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Saves.Runs;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Character;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards;

[Pool(typeof(OlgaCardPool))]
public abstract class OlgaCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();

    // ---- Lecturas PURAS compartidas (preview-safe) --------------------------------------------
    // `IsMutable &&` en todas: los getters de glow se consultan fuera de combate sobre el modelo
    // canónico, donde `Owner` lanza CanonicalModelException (que ningún `?.` atrapa) — gotcha de
    // KagetoraNpCard.

    /// <summary>Perdiste Vida este turno (marcador Expuesta).</summary>
    protected bool Exposed => IsMutable && Owner?.Creature != null && OlgaExposure.LostHpThisTurn(Owner.Creature);

    /// <summary>Contador de Expuesta: golpes que te quitaron Vida este turno enemigo (0-3, P3).</summary>
    protected int Exposures =>
        IsMutable && Owner?.Creature is { } creature ? OlgaExposure.Exposures(creature) : 0;

    /// <summary>Hay al menos una Amenaza para la Humanidad viva en el combate.</summary>
    protected bool ThreatPresent =>
        IsMutable && Owner?.Creature?.CombatState?.Enemies.Any(
            enemy => !enemy.IsDead && enemy.HasPower<ThreatToHumanityPower>()) == true;

    /// <summary>El objetivo es una Amenaza.</summary>
    protected static bool IsThreat(Creature? target) =>
        target != null && target.HasPower<ThreatToHumanityPower>();

    /// <summary>Estás jugando como Protectora del Orden Humano (Forma 3).</summary>
    protected bool IsGuardian => IsMutable && Owner?.Creature != null && Owner.Creature.HasPower<GuardianFormPower>();

    /// <summary>Saldo/cap reales; no presenta 300 como banco disponible desde NP1.</summary>
    protected IHoverTip NpHoverTip
    {
        get
        {
            var creature = IsMutable ? Owner?.Creature : null;
            var text = new LocString("cards", "UOLGAMARIEBEAST-UI.NP.description");
            text.Add("Current", creature == null ? 0 : NpCharge.Current(creature));
            text.Add("Max", creature == null ? NpChargePower.ManifestThreshold : NpCharge.Max(creature));
            return new HoverTip(new LocString("cards", "UOLGAMARIEBEAST-UI.NP.title"), text);
        }
    }

    /// <summary>Explica la prioridad del próximo crítico sin gastar ni cambiar la reserva.</summary>
    protected IHoverTip StarsHoverTip
    {
        get
        {
            var creature = IsMutable ? Owner?.Creature : null;
            var ready = creature?.GetPowerAmount<CritReadyPower>() > 0;
            var text = new LocString("cards", "UOLGAMARIEBEAST-UI.STARS.description");
            text.Add("Current", creature == null ? 0 : CritStars.Of(creature));
            var next = new LocString("cards", "UOLGAMARIEBEAST-UI.STARS." + (ready ? "ready" : "normal"));
            text.Add("Next", next.GetFormattedText());
            return new HoverTip(new LocString("cards", "UOLGAMARIEBEAST-UI.STARS.title"), text);
        }
    }
}

/// <summary>Carta con color de comando (Buster/Arts/Quick): activa <c>CommandBonusPower</c>.</summary>
public abstract class OlgaCommandCard(
    int cost, CardType type, CardRarity rarity, TargetType target, CommandType commandType) :
    OlgaCard(cost, type, rarity, target), ICommandTyped
{
    [SavedProperty]
    public CommandType CommandType { get; protected set; } = commandType;
    public virtual bool IsNoblePhantasm => false;
    public virtual int DamagePortions => 1;

    public void OverrideCommandType(CommandType type) => CommandType = type;
}
