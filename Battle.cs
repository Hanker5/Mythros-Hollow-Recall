using System.ComponentModel.DataAnnotations;

public enum BattleState
{
    Initializing,           // Set up first hero's turn
    MoveSelection,          // Player selecting move
    TargetSelection,        // Player selecting target
    ShowingMessage,         // Displaying message until Next button clicked
    ExecutingAITurns,       // AI creatures selecting moves
    ProcessingTurnOrder,    // Executing moves in speed order
    ShowingTurnStart,       // Display start-of-turn effects
    ShowingTurnEnd,         // Display end-of-turn effects
    BattleEnd              // Victory or defeat screen
}

public class Battle
{
    private readonly List<Creature> _heroes;
    private readonly List<Creature> _enemies;
    private readonly MoveExecutor _moveExecutor;
    private readonly Scene _battleScene;
    private readonly List<Button> _buttons;
    private List<Creature> _order;

    // State Machine
    private BattleState _currentState;
    private int _currentHeroIndex;
    private int _currentTurnCreatureIndex;
    private Creature _currentActingCreature;

    // UI Element References
    private readonly Text _hero1HealthText;
    private readonly Text _hero2HealthText;
    private readonly Text _enemy1HealthText;
    private readonly Text _enemy2HealthText;
    private readonly Text _promptText;

    // Message Queue System
    private readonly Queue<string> _messageQueue;
    private BattleState _stateBeforeMessage;

    // Move/Target Selection
    private Move _pendingMove;

    public Battle(List<Creature> heroes, List<Creature> enemies)
    {
        _heroes = heroes;
        _enemies = enemies;
        _moveExecutor = new MoveExecutor(this);

        // Initialize state machine
        _currentState = BattleState.Initializing;
        _currentHeroIndex = 0;
        _currentTurnCreatureIndex = 0;
        _messageQueue = new Queue<string>();

        CalculateTurnOrder();

        // Create UI and STORE REFERENCES
        const int FONT_WEIGHT = 20;
        const int FONT_SIZE = 50;

        Sprite hero1Sprite = new(100,50,3,_heroes[0].GetImage());
        _hero1HealthText = new Text(125,150, FONT_SIZE, FONT_SIZE, $"{_heroes[0].GetCurrentHealth()}", FONT_WEIGHT);

        Sprite hero2Sprite = new(100,225,3,_heroes[1].GetImage());
        _hero2HealthText = new Text(125,325, FONT_SIZE, FONT_SIZE, $"{_heroes[1].GetCurrentHealth()}", FONT_WEIGHT);

        Sprite enemy1Sprite = new(500,50,3,_enemies[0].GetImage());
        _enemy1HealthText = new Text(525,150, FONT_SIZE, FONT_SIZE, $"{_enemies[0].GetCurrentHealth()}", FONT_WEIGHT);

        Sprite enemy2Sprite = new(500,225,3,_enemies[1].GetImage());
        _enemy2HealthText = new Text(525,325, FONT_SIZE, FONT_SIZE, $"{_enemies[1].GetCurrentHealth()}", FONT_WEIGHT);

        _promptText = new Text(150,400,500, FONT_SIZE, "Battle Start!", FONT_WEIGHT);

        Button button1 = new(150,450,200,50,"","b1");
        Button button2 = new(400,450,200,50,"","b2");
        Button button3 = new(150,525,200,50,"","b3");
        Button button4 = new(400,525,200,50,"","b4");
        _buttons = new List<Button>([button1,button2,button3,button4]);

        _battleScene = new Scene([hero1Sprite,_hero1HealthText,hero2Sprite,_hero2HealthText,
                                  enemy1Sprite,_enemy1HealthText,enemy2Sprite,_enemy2HealthText,
                                  _promptText,button1,button2,button3,button4]);
    }

    public Scene GetScene() => _battleScene;

    public void Update(float deltaTime)
    {
        // Check for "Next" button click when showing message
        if (_currentState == BattleState.ShowingMessage)
        {
            string clickedId = _battleScene.GetClickedButtonId();
            if (clickedId == "b1") // "Next" button
            {
                if (_messageQueue.Count > 0)
                {
                    ShowNextMessage();
                }
                else
                {
                    _currentState = _stateBeforeMessage;
                }
            }
            return;
        }

        // State machine logic
        switch (_currentState)
        {
            case BattleState.Initializing:
                InitializeBattle();
                break;

            case BattleState.MoveSelection:
                UpdateMoveSelection();
                break;

            case BattleState.TargetSelection:
                UpdateTargetSelection();
                break;

            case BattleState.ExecutingAITurns:
                ExecuteAITurns();
                break;

            case BattleState.ProcessingTurnOrder:
                ProcessNextTurnCreature();
                break;

            case BattleState.ShowingTurnStart:
                ProcessStartOfTurnEffects();
                break;

            case BattleState.ShowingTurnEnd:
                ProcessEndOfTurnEffects();
                break;

            case BattleState.BattleEnd:
                // Battle is over, wait for scene change
                break;
        }
    }

    private void CalculateTurnOrder()
    {
        Random random = new();
        _order = [.. _heroes, .. _enemies];
        _order = [.. _order.OrderByDescending(c => c.GetSpeed()).ThenBy(c => random.Next())];
    }

    private void SetupMoveSelectionUI()
    {
        _promptText.SetText($"{_currentActingCreature.GetName()}'s turn - Select a move:");

        List<Move> moves = _currentActingCreature.GetMoves();
        for (int i = 0; i < 4; i++)
        {
            if (i < moves.Count)
            {
                _buttons[i].SetText(moves[i].GetName());
            }
            else
            {
                _buttons[i].SetText("");
            }
        }
    }

    private void SetupTargetSelectionUI()
    {
        _promptText.SetText($"Select target for {_pendingMove.GetName()}:");

        for (int i = 0; i < 4; i++)
        {
            if (i < _enemies.Count && _enemies[i].IsAlive())
            {
                _buttons[i].SetText(_enemies[i].GetName());
            }
            else
            {
                _buttons[i].SetText("");
            }
        }
    }

    private void UpdateHealthDisplays()
    {
        if (_heroes.Count > 0)
            _hero1HealthText.SetText($"{_heroes[0].GetCurrentHealth()}");

        if (_heroes.Count > 1)
            _hero2HealthText.SetText($"{_heroes[1].GetCurrentHealth()}");

        if (_enemies.Count > 0)
            _enemy1HealthText.SetText($"{_enemies[0].GetCurrentHealth()}");

        if (_enemies.Count > 1)
            _enemy2HealthText.SetText($"{_enemies[1].GetCurrentHealth()}");
    }

    private void EnqueueMessages(List<string> messages)
    {
        foreach (string msg in messages)
        {
            _messageQueue.Enqueue(msg);
            Console.WriteLine(msg); // Debug output
        }

        if (_messageQueue.Count > 0)
        {
            _stateBeforeMessage = _currentState;
            ShowNextMessage();
        }
    }

    private void ShowNextMessage()
    {
        if (_messageQueue.Count > 0)
        {
            string message = _messageQueue.Dequeue();
            _promptText.SetText(message);

            // Set up "Next" button
            _buttons[0].SetText("Next >");
            _buttons[1].SetText("");
            _buttons[2].SetText("");
            _buttons[3].SetText("");

            _currentState = BattleState.ShowingMessage;
        }
    }

    private void InitializeBattle()
    {
        _currentHeroIndex = 0;
        while (_currentHeroIndex < _heroes.Count && !_heroes[_currentHeroIndex].IsAlive())
        {
            _currentHeroIndex++;
        }

        if (_currentHeroIndex >= _heroes.Count)
        {
            EndBattle(false);
            return;
        }

        _currentActingCreature = _heroes[_currentHeroIndex];
        SetupMoveSelectionUI();
        _currentState = BattleState.MoveSelection;
    }

    private void UpdateMoveSelection()
    {
        string clickedId = _battleScene.GetClickedButtonId();
        if (clickedId == null) return;

        int moveIndex = clickedId switch
        {
            "b1" => 0,
            "b2" => 1,
            "b3" => 2,
            "b4" => 3,
            _ => -1
        };

        if (moveIndex < 0 || moveIndex >= _currentActingCreature.GetMoves().Count)
            return;

        _pendingMove = _currentActingCreature.GetMoves()[moveIndex];

        if (_pendingMove.GetTargetType() == TargetType.Self ||
            _pendingMove.GetTargetType() == TargetType.AllEnemies)
        {
            _currentActingCreature.SelectMove(_pendingMove);
            _currentActingCreature.SetTarget(_currentActingCreature);
            MoveToNextHero();
        }
        else
        {
            SetupTargetSelectionUI();
            _currentState = BattleState.TargetSelection;
        }
    }

    private void UpdateTargetSelection()
    {
        string clickedId = _battleScene.GetClickedButtonId();
        if (clickedId == null) return;

        int targetIndex = clickedId switch
        {
            "b1" => 0,
            "b2" => 1,
            "b3" => 2,
            "b4" => 3,
            _ => -1
        };

        if (targetIndex < 0 || targetIndex >= _enemies.Count)
            return;

        if (!_enemies[targetIndex].IsAlive())
            return;

        _currentActingCreature.SelectMove(_pendingMove);
        _currentActingCreature.SetTarget(_enemies[targetIndex]);
        MoveToNextHero();
    }

    private void MoveToNextHero()
    {
        _currentHeroIndex++;
        while (_currentHeroIndex < _heroes.Count && !_heroes[_currentHeroIndex].IsAlive())
        {
            _currentHeroIndex++;
        }

        if (_currentHeroIndex >= _heroes.Count)
        {
            _currentState = BattleState.ExecutingAITurns;
        }
        else
        {
            _currentActingCreature = _heroes[_currentHeroIndex];
            SetupMoveSelectionUI();
            _currentState = BattleState.MoveSelection;
        }
    }

    private void ExecuteAITurns()
    {
        foreach (Creature enemy in _enemies)
        {
            if (enemy.IsAlive())
            {
                enemy.RandomMove();
                enemy.SetTarget(_heroes[Random.Shared.Next(0, _heroes.Count)]);
            }
        }

        CalculateTurnOrder();
        _currentTurnCreatureIndex = 0;
        _currentState = BattleState.ShowingTurnStart;
    }

    private void ProcessStartOfTurnEffects()
    {
        List<string> allMessages = [];

        foreach (Creature creature in _order)
        {
            if (!creature.IsAlive()) continue;

            var messages = creature.ProcessTurnEffects(isStartOfTurn: true);
            allMessages.AddRange(messages);
        }

        UpdateHealthDisplays();

        if (allMessages.Count > 0)
        {
            _stateBeforeMessage = BattleState.ProcessingTurnOrder;
            EnqueueMessages(allMessages);
        }
        else
        {
            _currentState = BattleState.ProcessingTurnOrder;
        }
    }

    private void ProcessNextTurnCreature()
    {
        if (_currentTurnCreatureIndex >= _order.Count)
        {
            _currentState = BattleState.ShowingTurnEnd;
            return;
        }

        Creature attacker = _order[_currentTurnCreatureIndex];
        _currentTurnCreatureIndex++;

        if (!attacker.IsAlive())
        {
            return;
        }

        Move selectedMove = attacker.GetSelectedMove();
        List<Creature> potentialTargets = _heroes.Contains(attacker) ? _enemies : _heroes;

        List<string> messages = [$"{attacker.GetName()} used {selectedMove.GetName()}!"];

        MoveExecutionContext context = _moveExecutor.ExecuteMove(attacker, selectedMove, potentialTargets);
        messages.AddRange(context.Messages);

        UpdateHealthDisplays();

        if (CheckBattleEnd())
        {
            return;
        }

        _stateBeforeMessage = BattleState.ProcessingTurnOrder;
        EnqueueMessages(messages);
    }

    private void ProcessEndOfTurnEffects()
    {
        List<string> allMessages = [];

        foreach (Creature creature in _order)
        {
            if (!creature.IsAlive()) continue;

            var messages = creature.ProcessTurnEffects(isStartOfTurn: false);
            allMessages.AddRange(messages);
        }

        UpdateHealthDisplays();

        if (CheckBattleEnd())
        {
            return;
        }

        if (allMessages.Count > 0)
        {
            _stateBeforeMessage = BattleState.Initializing;
            EnqueueMessages(allMessages);
        }
        else
        {
            _currentState = BattleState.Initializing;
        }
    }

    private bool CheckBattleEnd()
    {
        int heroesAlive = _heroes.Count(h => h.IsAlive());
        int enemiesAlive = _enemies.Count(e => e.IsAlive());

        if (heroesAlive == 0)
        {
            EndBattle(false);
            return true;
        }
        else if (enemiesAlive == 0)
        {
            EndBattle(true);
            return true;
        }

        return false;
    }

    private void EndBattle(bool victory)
    {
        _promptText.SetText(victory ? "You Win!" : "You Lose.");

        _buttons[0].SetText("Return");
        _buttons[1].SetText("");
        _buttons[2].SetText("");
        _buttons[3].SetText("");

        _currentState = BattleState.BattleEnd;
    }

}