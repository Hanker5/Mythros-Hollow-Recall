public enum TargetType
{
    SingleEnemy,
    AllEnemies,
    SingleAlly,
    Self,
    AllAllies,
    AllCreatures 
}

public enum EffectTiming
{
    BeforeDamage,
    OnHit,
    AfterDamage,
    OnMiss,
    StartOfTurn,
    EndOfTurn
}

public enum StatusType
{
    None,
    Burn,        // Deals damage each turn, reduces attack
    Poison,      // Deals damage each turn
    Paralysis,   // Reduces speed, chance to not move
    Sleep,       // Cannot move for duration
    Freeze,      // Cannot move, chance to thaw each turn
    Confusion,   // May hurt self instead of attacking
    Flinch,      // Cannot move this turn only
    Curse        // Deals increasing damage each turn
}

public enum StatType
{
    Attack,
    Defense,
    Speed,
    Accuracy,
    Evasiveness
}
