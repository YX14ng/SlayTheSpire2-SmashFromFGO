namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Meta;

/// <summary>Los cinco 追加技能 (acta §6). El orden es el del bitmask: 2 bits por append (nivel 0-2).</summary>
public enum AppendKind
{
    /// <summary>魔力装填 — empezás cada combate con +10 → +20 de Carga NP.</summary>
    MagicCharge = 0,
    /// <summary>追撃技巧向上 — el Decreto pega +3 → +6 (por encima del tope +15).</summary>
    ExtraAttack = 1,
    /// <summary>特攻技巧向上 — daño crítico +10 % → +20 %.</summary>
    CriticalSkill = 2,
    /// <summary>技能再装填 (versión B) — tu primera conversión de cada combate deja +20 → +50 NP.</summary>
    SkillReload = 3,
    /// <summary>対Pretender適性 re-tematizado — +10 % → +20 % de daño contra Amenazas.</summary>
    AntiThreat = 4,
}

/// <summary>Máscara de niveles: 2 bits por append. -1 = todavía no materializada en esta run.</summary>
public static class OlgaAppends
{
    public const int Count = 5;
    public const int MaxLevel = 2;
    public const int Unset = -1;

    public static int Level(int mask, AppendKind kind) =>
        mask < 0 ? 0 : (mask >> (2 * (int)kind)) & 0b11;

    public static int WithLevel(int mask, AppendKind kind, int level)
    {
        var shift = 2 * (int)kind;
        var cleared = Math.Max(0, mask) & ~(0b11 << shift);
        return cleared | (Math.Clamp(level, 0, MaxLevel) << shift);
    }

    public static int ActiveCount(int mask) =>
        Enumerable.Range(0, Count).Count(i => Level(mask, (AppendKind)i) > 0);

    public static int Encode(IReadOnlyList<int> levels)
    {
        var mask = 0;
        for (var i = 0; i < Count && i < levels.Count; i++) mask = WithLevel(mask, (AppendKind)i, levels[i]);
        return mask;
    }

    // Valores por nivel (bajo, alto), acta §6.
    public static int MagicChargeNp(int level) => level switch { 1 => 10, 2 => 20, _ => 0 };
    public static int ExtraAttackBonus(int level) => level switch { 1 => 3, 2 => 6, _ => 0 };
    /// <summary>
    /// 特攻技巧向上 (§17): bono al factor crítico, compuesto antes de multiplicar el daño.
    /// El TOTAL pasa de ×1,5 a ×1,6 / ×1,7 sin dividir por ×1,5 y perder precisión.
    /// </summary>
    public static decimal CriticalBonus(int level) => level switch
    {
        1 => 0.1m,
        2 => 0.2m,
        _ => 0m
    };
    public static int SkillReloadNp(int level) => level switch { 1 => 20, 2 => 50, _ => 0 };
    public static decimal AntiThreatMultiplier(int level) => level switch { 1 => 1.10m, 2 => 1.20m, _ => 1m };
}
