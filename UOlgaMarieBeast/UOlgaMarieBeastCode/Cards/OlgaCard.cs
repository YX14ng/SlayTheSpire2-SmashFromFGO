using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Saves.Runs;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Character;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Cards;

[Pool(typeof(OlgaCardPool))]
public abstract class OlgaCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    private string PortraitAsset => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    private string BigPortraitAsset => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    public override string CustomPortraitPath => ResourceLoader.Exists(BigPortraitAsset)
        ? BigPortraitAsset : "res://FGOCore/images/card_portraits/big/card.png";
    public override string PortraitPath => ResourceLoader.Exists(PortraitAsset)
        ? PortraitAsset : "res://FGOCore/images/card_portraits/card.png";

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
