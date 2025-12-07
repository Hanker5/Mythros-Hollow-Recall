// DamageEffect - handles the actual damage
public class DamageEffect : MoveEffect
{
    public DamageEffect() : base(EffectTiming.OnHit) { }

    public override void Apply(Creature user, Creature target, MoveExecutionContext context)
    {
        if (!context._didHit) return;

        int damage = CalculateDamage(user, target, context._move, context._wasCrit);
        target.Damage(damage);
        context._damageDealt = damage;
        context.AddMessage($"{target.GetName()} took {damage} damage.");
    }

    private int CalculateDamage(Creature attacker, Creature defender, Move move, bool isCrit)
    {
        // Your existing damage formula
        float random = Random.Shared.NextSingle() * 0.15f + 0.85f;
        float crit = isCrit ? 1.5f : 1.0f;
        float baseDamage = ((2 * attacker.GetLevel() / 5 + 2) * move.GetPower() *
                           move.GetAccuracy() / (defender.GetDefense() * 2.5f) / 50) + 2;
        return (int)Math.Round(baseDamage * random * crit);
    }

    public override string GetDescription() => "Deals damage";
}

// ApplyStatusEffect - applies status conditions
public class ApplyStatusEffect : MoveEffect
{
    private readonly StatusType _statusType;
    private readonly int _duration;
    private readonly int _potency; // For effects like poison (damage per turn)

    public ApplyStatusEffect(StatusType statusType, int duration, int potency = 0,
                            EffectTiming timing = EffectTiming.OnHit, float chance = 1.0f)
        : base(timing, chance)
    {
        _statusType = statusType;
        _duration = duration;
        _potency = potency;
    }

    public override void Apply(Creature user, Creature target, MoveExecutionContext context)
    {
        if (!ShouldApply()) return;

        StatusEffect status = new StatusEffect(_statusType, _duration, _potency);
        bool applied = target.GetEffectManager().AddStatusEffect(status);

        if (applied)
        {
            context.AddMessage($"{target.GetName()} is now {_statusType.ToString().ToLower()}!");
        }
        else
        {
            context.AddMessage($"{target.GetName()} is already {_statusType.ToString().ToLower()}.");
        }
    }

    public override string GetDescription() =>
        $"Has {(_chance * 100)}% chance to inflict {_statusType} for {_duration} turns";
}

// ApplyStatModifierEffect - applies buffs/debuffs
public class ApplyStatModifierEffect : MoveEffect
{
    private readonly StatType _statType;
    private readonly int _stages; // -6 to +6 (Pokemon-style stat stages)
    private readonly int _duration; // -1 for permanent (until battle ends)
    private readonly bool _targetsSelf;

    public ApplyStatModifierEffect(StatType statType, int stages, int duration = -1,
                                  bool targetsSelf = false,
                                  EffectTiming timing = EffectTiming.AfterDamage,
                                  float chance = 1.0f)
        : base(timing, chance)
    {
        _statType = statType;
        _stages = stages;
        _duration = duration;
        _targetsSelf = targetsSelf;
    }

    public override void Apply(Creature user, Creature target, MoveExecutionContext context)
    {
        if (!ShouldApply()) return;

        Creature affectedCreature = _targetsSelf ? user : target;
        StatModifier modifier = new StatModifier(_statType, _stages, _duration);

        affectedCreature.GetEffectManager().AddStatModifier(modifier);

        string statName = _statType.ToString();
        string change = _stages > 0 ? "rose" : "fell";
        string amount = Math.Abs(_stages) > 1 ? "sharply " : "";

        context.AddMessage($"{affectedCreature.GetName()}'s {statName} {amount}{change}!");
    }

    public override string GetDescription()
    {
        string direction = _stages > 0 ? "raises" : "lowers";
        string target = _targetsSelf ? "user's" : "target's";
        return $"{direction} {target} {_statType} by {Math.Abs(_stages)} stage(s)";
    }
}

// RecoilEffect - deals damage to user
public class RecoilEffect : MoveEffect
{
    private readonly float _recoilPercent; // Percent of damage dealt

    public RecoilEffect(float recoilPercent) : base(EffectTiming.AfterDamage)
    {
        _recoilPercent = recoilPercent;
    }

    public override void Apply(Creature user, Creature target, MoveExecutionContext context)
    {
        if (context._damageDealt <= 0) return;

        int recoilDamage = (int)Math.Max(1, context._damageDealt * _recoilPercent);
        user.Damage(recoilDamage);
        context.AddMessage($"{user.GetName()} took {recoilDamage} recoil damage!");
    }

    public override string GetDescription() =>
        $"User takes {_recoilPercent * 100}% of damage dealt as recoil";
}

// FlinchEffect - prevents target from moving this turn
public class FlinchEffect : MoveEffect
{
    public FlinchEffect(float chance = 0.3f) : base(EffectTiming.OnHit, chance) { }

    public override void Apply(Creature user, Creature target, MoveExecutionContext context)
    {
        if (!ShouldApply()) return;

        // Flinch only works if user is faster
        if (user.GetSpeed() > target.GetSpeed())
        {
            StatusEffect flinch = new StatusEffect(StatusType.Flinch, 1, 0);
            target.GetEffectManager().AddStatusEffect(flinch);
            context.AddMessage($"{target.GetName()} flinched!");
        }
    }

    public override string GetDescription() =>
        $"{_chance * 100}% chance to make target flinch (if faster)";
}

// HealEffect - heals user or target
public class HealEffect : MoveEffect
{
    private readonly int _amount;
    private readonly bool _isPercentage;
    private readonly bool _healsSelf;

    public HealEffect(int amount, bool isPercentage = true, bool healsSelf = true,
                     EffectTiming timing = EffectTiming.OnHit)
        : base(timing)
    {
        _amount = amount;
        _isPercentage = isPercentage;
        _healsSelf = healsSelf;
    }

    public override void Apply(Creature user, Creature target, MoveExecutionContext context)
    {
        Creature healTarget = _healsSelf ? user : target;

        int healAmount;
        if (_isPercentage)
        {
            healAmount = (int)(healTarget.GetMaxHealth() * (_amount / 100.0f));
        }
        else
        {
            healAmount = _amount;
        }

        healTarget.Heal(healAmount);
        context.AddMessage($"{healTarget.GetName()} recovered {healAmount} HP!");
    }

    public override string GetDescription() =>
        _isPercentage ? $"Heals {_amount}% HP" : $"Heals {_amount} HP";
}
