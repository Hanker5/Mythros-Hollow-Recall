public abstract class MoveEffect
{
    protected EffectTiming _timing;
    protected float _chance; // 0.0 to 1.0, chance this effect applies

    protected MoveEffect(EffectTiming timing, float chance = 1.0f)
    {
        _timing = timing;
        _chance = chance;
    }

    public EffectTiming GetTiming() => _timing;
    public float GetChance() => _chance;

    // Returns true if effect should be applied based on chance
    public bool ShouldApply()
    {
        return Random.Shared.NextSingle() <= _chance;
    }

    // Each effect type implements its own application logic
    public abstract void Apply(Creature user, Creature target, MoveExecutionContext context);

    // Optional: Return description for UI/logging
    public virtual string GetDescription() => "Effect";
}
