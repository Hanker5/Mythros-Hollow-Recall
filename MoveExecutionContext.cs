public class MoveExecutionContext
{
    public Move _move { get; }
    public Creature _user { get; }
    public List<Creature> _targets { get; }
    public bool _didHit { get; internal set; }
    public bool _wasCrit { get; internal set; }
    public int _damageDealt { get; set; }
    private readonly List<string> _messages = [];

    public IReadOnlyList<string> messages => _messages;

    public MoveExecutionContext(Move move, Creature user, List<Creature> targets)
    {
        _move = move;
        _user = user;
        _targets = targets;
        _didHit = false;
        _wasCrit = false;
        _damageDealt = 0;
    }

    public void AddMessage(string message)
    {
        _messages.Add(message);
    }
}
