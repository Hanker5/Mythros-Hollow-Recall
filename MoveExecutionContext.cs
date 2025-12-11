public class MoveExecutionContext
{
    public Move Move { get; }
    public Creature User { get; }
    public List<Creature> Targets { get; }
    public bool DidHit { get; internal set; }
    public bool WasCrit { get; internal set; }
    public int DamageDealt { get; set; }
    private readonly List<string> _messages = [];

    public IReadOnlyList<string> Messages => _messages;

    public MoveExecutionContext(Move move, Creature user, List<Creature> targets)
    {
        Move = move;
        User = user;
        Targets = targets;
        DidHit = false;
        WasCrit = false;
        DamageDealt = 0;
    }

    public void AddMessage(string message)
    {
        _messages.Add(message);
    }
}
