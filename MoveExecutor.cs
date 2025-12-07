public class MoveExecutor
{
    private readonly Battle _battle;

    public MoveExecutor(Battle battle)
    {
        _battle = battle;
    }

    // Main execution method
    public MoveExecutionContext ExecuteMove(Creature user, Move move, List<Creature> potentialTargets)
    {
        // Determine actual targets based on move's targeting type
        List<Creature> actualTargets = ResolveTargets(move, user, potentialTargets);

        MoveExecutionContext context = new MoveExecutionContext(move, user, actualTargets);

        // Check if user can act
        if (!user.CanAct(out string actionMessage))
        {
            context.AddMessage(actionMessage);
            return context;
        }

        // Execute move on each target
        foreach (Creature target in actualTargets)
        {
            if (!target.IsAlive()) continue;

            ExecuteMoveOnTarget(user, target, move, context);
        }

        return context;
    }

    private void ExecuteMoveOnTarget(Creature user, Creature target, Move move,
                                     MoveExecutionContext context)
    {
        // Determine hit/miss
        context._didHit = DoesMoveHit(user, target, move);

        if (context._didHit)
        {
            context._wasCrit = IsCrit();

            // Apply effects in order by timing
            ApplyEffectsAtTiming(EffectTiming.BeforeDamage, user, target, context);
            ApplyEffectsAtTiming(EffectTiming.OnHit, user, target, context);
            ApplyEffectsAtTiming(EffectTiming.AfterDamage, user, target, context);
        }
        else
        {
            context.AddMessage($"{user.GetName()}'s attack missed!");
            ApplyEffectsAtTiming(EffectTiming.OnMiss, user, target, context);
        }
    }

    private void ApplyEffectsAtTiming(EffectTiming timing, Creature user,
                                     Creature target, MoveExecutionContext context)
    {
        foreach (var effect in context._move.GetEffects())
        {
            if (effect.GetTiming() == timing)
            {
                effect.Apply(user, target, context);
            }
        }
    }

    private List<Creature> ResolveTargets(Move move, Creature user,
                                         List<Creature> potentialTargets)
    {
        switch (move.GetTargetType())
        {
            case TargetType.SingleEnemy:
                return [user.GetTarget()];

            case TargetType.AllEnemies:
                return potentialTargets.Where(c => c.IsAlive()).ToList();

            case TargetType.Self:
                return [user];

            case TargetType.SingleAlly:
                return [user.GetTarget()];

            case TargetType.AllAllies:
                // Would need Battle to provide ally list
                return [user]; // Simplified

            case TargetType.AllCreatures:
                // Would need all creatures on battlefield
                return potentialTargets;

            default:
                return [user.GetTarget()];
        }
    }

    private bool DoesMoveHit(Creature attacker, Creature defender, Move move)
    {
        // Always hit for moves with 100% accuracy and no damage
        if (move.GetAccuracy() >= 100 && move.GetPower() == 0)
        {
            return true;
        }

        float multiplier = (attacker.GetAccuracy() + 50f) / (defender.GetEvasiveness() + 50f);
        float baseAccuracy = move.GetAccuracy() / 100.0f;
        float hitChance = Math.Clamp(baseAccuracy * multiplier, 0.01f, 0.99f);

        return Random.Shared.NextSingle() <= hitChance;
    }

    private bool IsCrit()
    {
        return Random.Shared.Next(1, 25) >= 24;
    }
}
