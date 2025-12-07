public class EffectManager
{
    private readonly Creature _owner;
    private readonly List<StatusEffect> _activeStatuses = [];
    private readonly Dictionary<StatType, List<StatModifier>> _statModifiers = [];

    public EffectManager(Creature owner)
    {
        _owner = owner;

        // Initialize dictionary for all stat types
        foreach (StatType stat in Enum.GetValues(typeof(StatType)))
        {
            _statModifiers[stat] = [];
        }
    }

    // --- Status Effect Management ---

    public bool AddStatusEffect(StatusEffect status)
    {
        // Check if creature already has this status type
        if (HasStatus(status.GetStatusType()))
        {
            return false; // Cannot apply duplicate status
        }

        _activeStatuses.Add(status);
        return true;
    }

    public bool HasStatus(StatusType type)
    {
        return _activeStatuses.Any(s => s.GetStatusType() == type);
    }

    public StatusEffect GetStatus(StatusType type)
    {
        return _activeStatuses.FirstOrDefault(s => s.GetStatusType() == type);
    }

    public void RemoveStatus(StatusType type)
    {
        _activeStatuses.RemoveAll(s => s.GetStatusType() == type);
    }

    public IReadOnlyList<StatusEffect> GetAllStatuses() => _activeStatuses;

    // Process status effects at start/end of turn
    public List<string> ProcessStatusEffects()
    {
        List<string> messages = [];

        foreach (var status in _activeStatuses)
        {
            messages.AddRange(status.ProcessEffect(_owner));
            status.DecrementDuration();
        }

        // Remove expired statuses
        _activeStatuses.RemoveAll(s => s.IsExpired());

        return messages;
    }

    // Check if any status prevents action
    public bool CanAct(out string message)
    {
        message = "";

        foreach (var status in _activeStatuses)
        {
            if (status.PreventsAction(out string statusMessage))
            {
                message = $"{_owner.GetName()} {statusMessage}";

                // Handle confusion self-damage
                if (status.GetStatusType() == StatusType.Confusion)
                {
                    int confusionDamage = _owner.GetAttack() / 2;
                    _owner.Damage(confusionDamage);
                    message += $" {_owner.GetName()} took {confusionDamage} damage!";
                }

                return false;
            }
        }

        return true;
    }

    // --- Stat Modifier Management ---

    public void AddStatModifier(StatModifier modifier)
    {
        _statModifiers[modifier.GetStatType()].Add(modifier);

        // Enforce stage limits: calculate total stages and cap at +/-6
        ClampStatModifiers(modifier.GetStatType());
    }

    private void ClampStatModifiers(StatType stat)
    {
        int totalStages = _statModifiers[stat].Sum(m => m.GetStages());

        if (totalStages > 6 || totalStages < -6)
        {
            // Remove excess modifiers (FIFO)
            while (totalStages > 6 || totalStages < -6)
            {
                var toRemove = _statModifiers[stat].First();
                totalStages -= toRemove.GetStages();
                _statModifiers[stat].Remove(toRemove);
            }
        }
    }

    public float GetStatMultiplier(StatType stat)
    {
        // Calculate cumulative multiplier from all active modifiers
        int totalStages = _statModifiers[stat].Sum(m => m.GetStages());
        totalStages = Math.Clamp(totalStages, -6, 6);

        // Convert stages to multiplier
        if (totalStages >= 0)
        {
            return (2.0f + totalStages) / 2.0f;
        }
        else
        {
            return 2.0f / (2.0f - totalStages);
        }
    }

    // Process stat modifiers at end of turn
    public void ProcessStatModifiers()
    {
        foreach (var statType in _statModifiers.Keys.ToList())
        {
            foreach (var modifier in _statModifiers[statType].ToList())
            {
                modifier.DecrementDuration();
                if (modifier.IsExpired())
                {
                    _statModifiers[statType].Remove(modifier);
                }
            }
        }
    }

    public void ClearAllModifiers()
    {
        foreach (var list in _statModifiers.Values)
        {
            list.Clear();
        }
    }

    // Clear all effects (for battle end)
    public void ClearAllEffects()
    {
        _activeStatuses.Clear();
        ClearAllModifiers();
    }
}
