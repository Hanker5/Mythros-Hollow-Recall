using System.ComponentModel.Design;
using System.Configuration.Assemblies;

public class Creature
{
    private string _name;
    private int _baseHealth;
    private int _currentHealth;
    private int _baseAttack;
    private int _baseDefense;
    private int _baseEvasivness;
    private int _baseAccuracy;
    private int _baseSpeed;
    private int _exp;
    private int _level;
    private List<Move> _moves;
    private Move _selectedMove;
    private Creature _selectedTarget;
    private bool _isAlive;
    private EffectManager _effectManager;
    private string _imageFile;
    public Creature(
        string name,
        int baseHealth,
        int baseAttack,
        int baseDefense,
        int baseSpeed,
        int baseEvasivness,
        int baseAccuracy,
        int exp,
        int level,
        List<Move> moves,
        bool isAlive,
        string imageFile)
    {
        _name = name;
        _baseHealth = baseHealth;
        _currentHealth = baseHealth * 3 * level / 100 + level * 2 + 25;
        _baseAttack = baseAttack;
        _baseDefense = baseDefense;
        _baseSpeed = baseSpeed;
        _baseEvasivness = baseEvasivness;
        _baseAccuracy = baseAccuracy;
        _exp = exp;
        _level = level;
        _moves = moves;
        _isAlive = isAlive;
        _effectManager = new EffectManager(this);
        _imageFile = imageFile;
    }
    public Creature(
        string name,
        int baseHealth,
        int currentHealth,
        int baseAttack,
        int baseDefense,
        int baseSpeed,
        int baseEvasivness,
        int baseAccuracy,
        int exp,
        int level,
        List<Move> moves,
        bool isAlive)
    {
        _name = name;
        _baseHealth = baseHealth;
        _currentHealth = currentHealth;
        _baseAttack = baseAttack;
        _baseDefense = baseDefense;
        _baseSpeed = baseSpeed;
        _baseEvasivness = baseEvasivness;
        _baseAccuracy = baseAccuracy;
        _exp = exp;
        _level = level;
        _moves = moves;
        _isAlive = isAlive;
        _effectManager = new EffectManager(this);
    }
    // Gets
    public string GetName()
    {
        return _name;
    }
    public int GetMaxHealth() => _baseHealth * 3 * _level / 100 + _level * 2 + 25;

    public int GetCurrentHealth() => _currentHealth;
    public int GetAttack()
    {
        int baseAttack = _baseAttack * 2 * _level / 100 + 5;
        float multiplier = _effectManager.GetStatMultiplier(StatType.Attack);

        // Check for burn status (halves attack)
        if (_effectManager.HasStatus(StatusType.Burn))
        {
            multiplier *= 0.5f;
        }

        return (int)(baseAttack * multiplier);
    }
    public int GetDefense()
    {
        int baseDefense = _baseDefense * 2 * _level / 100 + 5;
        float multiplier = _effectManager.GetStatMultiplier(StatType.Defense);
        return (int)(baseDefense * multiplier);
    }
    public int GetEvasiveness()
    {
        int baseEvasiveness = _baseEvasivness * 2 * _level / 100 + 5;
        float multiplier = _effectManager.GetStatMultiplier(StatType.Evasiveness);
        return (int)(baseEvasiveness * multiplier);
    }
    public int GetAccuracy()
    {
        int baseAccuracy = _baseAccuracy * 2 * _level / 100 + 5;
        float multiplier = _effectManager.GetStatMultiplier(StatType.Accuracy);
        return (int)(baseAccuracy * multiplier);
    }
    public int GetSpeed()
    {
        int baseSpeed = _baseSpeed * 2 * _level / 100 + 5;
        float multiplier = _effectManager.GetStatMultiplier(StatType.Speed);

        // Check for paralysis (quarters speed)
        if (_effectManager.HasStatus(StatusType.Paralysis))
        {
            multiplier *= 0.25f;
        }

        return (int)(baseSpeed * multiplier);
    }
    public int GetLevel() => _level;
    public Creature GetTarget() => _selectedTarget;
    public Move GetSelectedMove() => _selectedMove;
    public bool IsAlive() => _isAlive;
    public EffectManager GetEffectManager() => _effectManager;
    public string GetImage() => _imageFile;

    public void Damage(int damage)
    {
        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Faint();
        }
    }
    public void Faint()
    {
        _isAlive = false;
    }
    public void Heal(int amount)
    {
        _currentHealth = Math.Min(_currentHealth + amount, GetMaxHealth());
    }
    // Process turn-based effects
    public List<string> ProcessTurnEffects(bool isStartOfTurn)
    {
        if (isStartOfTurn)
        {
            return _effectManager.ProcessStatusEffects();
        }
        else
        {
            _effectManager.ProcessStatModifiers();
            return new List<string>();
        }
    }
    // Check if can act this turn
    public bool CanAct(out string message)
    {
        return _effectManager.CanAct(out message);
    }
    public List<Move> GetMoves() => _moves;
    public void SelectMove()
    {
        Console.WriteLine($"What Move Would you like {_name} to use?");
        int i = 0;
        foreach (Move move in _moves)
        {
            i++;
            Console.WriteLine($"{i}. {move.GetName()}");
        }
        Console.Write("Enter a number: ");
        int selection = int.Parse(Console.ReadLine());
        _selectedMove = _moves[selection - 1];
    }
    public void SelectMove(Move move)
    {
        _selectedMove = move;
    }
    public void SetTarget(Creature target)
    {
        _selectedTarget = target;
    }
    public void RandomMove()
    {
        _selectedMove = _moves[Random.Shared.Next(0,_moves.Count())];
    }
}