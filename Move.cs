public class Move
{
    private string _name;
    private int _power;
    private float _accuracy;
    private TargetType _targetType;
    private List<MoveEffect> _effects;

    public Move(string name, int power, float accuracy, TargetType targetType, List<MoveEffect> effects)
    {
        _name = name;
        _power = power;
        _accuracy = accuracy;
        _targetType = targetType;
        _effects = effects ?? new List<MoveEffect>();
    }

    public string GetName()
    {
        return _name;
    }
    public float GetAccuracy()
    {
        return _accuracy;
    }
    public int GetPower()
    {
        return _power;
    }
    public TargetType GetTargetType()
    {
        return _targetType;
    }
    public List<MoveEffect> GetEffects()
    {
        return _effects;
    }
}