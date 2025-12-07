public class StatusEffect
{
    private readonly StatusType _type;
    private int _duration; // Turns remaining (-1 = infinite)
    private readonly int _potency;  // Used for damage-dealing status (e.g., poison strength)
    private int _turnCount; // How many turns this has been active

    public StatusEffect(StatusType type, int duration, int potency)
    {
        _type = type;
        _duration = duration;
        _potency = potency;
        _turnCount = 0;
    }

    public StatusType GetStatusType() => _type;
    public int GetDuration() => _duration;
    public int GetPotency() => _potency;
    public int GetTurnCount() => _turnCount;

    public void DecrementDuration()
    {
        if (_duration > 0) 
        {
            _duration--;
        }
        _turnCount++;
    }

    public bool IsExpired() => _duration == 0;

    // Process the effect at start/end of turn
    public List<string> ProcessEffect(Creature creature)
    {
        List<string> messages = [];

        switch (_type)
        {
            case StatusType.Burn:
                int burnDamage = Math.Max(1, creature.GetMaxHealth() / 16);
                creature.Damage(burnDamage);
                messages.Add($"{creature.GetName()} took {burnDamage} burn damage!");
                break;

            case StatusType.Poison:
                int poisonDamage = Math.Max(_potency, creature.GetMaxHealth() / 8);
                creature.Damage(poisonDamage);
                messages.Add($"{creature.GetName()} took {poisonDamage} poison damage!");
                break;

            case StatusType.Curse:
                int curseDamage = (creature.GetMaxHealth() / 16) * _turnCount;
                creature.Damage(curseDamage);
                messages.Add($"{creature.GetName()} took {curseDamage} curse damage!");
                break;
        }

        return messages;
    }

    // Check if this status prevents action this turn
    public bool PreventsAction(out string message)
    {
        message = "";

        switch (_type)
        {
            case StatusType.Sleep:
                message = "is fast asleep!";
                return true;

            case StatusType.Freeze:
                // 20% chance to thaw
                if (Random.Shared.NextSingle() < 0.2f)
                {
                    message = "thawed out!";
                    _duration = 0; // End freeze
                    return false;
                }
                message = "is frozen solid!";
                return true;

            case StatusType.Paralysis:
                // 25% chance to be fully paralyzed
                if (Random.Shared.NextSingle() < 0.25f)
                {
                    message = "is paralyzed! It can't move!";
                    return true;
                }
                return false;

            case StatusType.Flinch:
                message = "flinched!";
                return true;

            case StatusType.Confusion:
                // 33% chance to hurt self
                if (Random.Shared.NextSingle() < 0.33f)
                {
                    message = "hurt itself in confusion!";
                    return true; // Will need special handling for self-damage
                }
                return false;
        }

        return false;
    }
}
