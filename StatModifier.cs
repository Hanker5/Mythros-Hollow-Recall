public class StatModifier
{
    private readonly StatType _statType;
    private readonly int _stages;
    private int _duration; // -1 = permanent (until battle ends)

    public StatModifier(StatType statType, int stages, int duration)
    {
        _statType = statType;
        _stages = Math.Clamp(stages, -6, 6);
        _duration = duration;
    }

    public StatType GetStatType() => _statType;
    public int GetStages() => _stages;
    public int GetDuration() => _duration;

    public void DecrementDuration()
    {
        if (_duration > 0) _duration--;
    }

    public bool IsExpired() => _duration == 0;

    // Returns the multiplier for this stat stage
    // Stage 0 = 1.0x, +1 = 1.5x, +2 = 2.0x, -1 = 0.67x, etc.
    public float GetMultiplier()
    {
        if (_stages >= 0)
        {
            return (2.0f + _stages) / 2.0f;
        }
        else
        {
            return 2.0f / (2.0f - _stages);
        }
    }
}
