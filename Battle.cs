using System.ComponentModel.DataAnnotations;

public class Battle
{
    private List<Creature> _heroes;
    private List<Creature> _enemies;
    private List<Creature> _order;
    private MoveExecutor _moveExecutor;
    private Scene _battleScene;

    public Battle(List<Creature> heroes, List<Creature> enemies)
    {
        _heroes = heroes;
        _enemies = enemies;
        _moveExecutor = new MoveExecutor(this);
        CalculateTurnOrder();
        Sprite hero1 = new Sprite(200,200,3,_heroes[0].GetImage());
        Text hero1Health = new Text(200,250,100,50,$"{_heroes[0].GetCurrentHealth}",10);
        Sprite hero2 = new Sprite(200,400,3,_heroes[1].GetImage());
        Text hero2Health = new Text(200,450,100,50,$"{_heroes[1].GetCurrentHealth}",10);
        Sprite enemy1 = new Sprite(500,200,3,_enemies[0].GetImage());
        Text enemy1Health = new Text(500,250,100,50,$"{_enemies[0].GetCurrentHealth}",10);
        Sprite enemy2 = new Sprite(500,400,3,_enemies[1].GetImage());
        Text enemy2Health = new Text(500,450,100,50,$"{_enemies[0].GetCurrentHealth}",10);
        _battleScene = new Scene([hero1,hero1Health,hero2,hero2Health,enemy1,enemy1Health,enemy2,enemy2Health]);
    }
    public Scene GetScene() => _battleScene;
    private void CalculateTurnOrder()
    {
        Random random = new Random();
        _order = [.. _heroes, .. _enemies];
        _order = _order.OrderByDescending(c => c.GetSpeed()).ThenBy(c => random.Next()).ToList();
    }
    public void RunBattle()
    {
        bool battleEnd = false;
        while (!battleEnd)
        {
            // player selects hero moves and targets
            foreach (Creature hero in _heroes)
            {
                if (hero.IsAlive())
                {
                    Console.Clear();
                    DisplayHealth();
                    hero.SelectMove();
                    SelectTarget(hero, _enemies);
                }
            }

            // enemies select random moves and targets
            foreach (Creature enemy in _enemies)
            {
                if (enemy.IsAlive())
                {
                    enemy.RandomMove();
                    enemy.SetTarget(_heroes[Random.Shared.Next(0, _heroes.Count())]);
                }
            }
            
            // recalculate turn order incase of stat changes
            CalculateTurnOrder();

            // --- Start of Turn Effects ---
            foreach (Creature creature in _order)
            {
                if (!creature.IsAlive()) continue;

                var messages = creature.ProcessTurnEffects(isStartOfTurn: true);
                foreach (var msg in messages)
                {
                    Console.WriteLine(msg);
                }
            }

            // each creature uses its selected move on its target
            foreach (Creature attacker in _order)
            {
                if (!attacker.IsAlive()) continue;

                Console.Clear();
                DisplayHealth();

                Move selectedMove = attacker.GetSelectedMove();
                Console.WriteLine($"{attacker.GetName()} used {selectedMove.GetName()}!");

                // Determine targets based on which team attacker is on
                List<Creature> potentialTargets = _heroes.Contains(attacker) ? _enemies : _heroes;

                // Execute move through MoveExecutor
                MoveExecutionContext context = _moveExecutor.ExecuteMove(
                    attacker, selectedMove, potentialTargets);

                // Display all messages from execution
                foreach (var message in context.messages)
                {
                    Console.WriteLine(message);
                }

                Console.ReadLine();
            }

            // --- End of Turn Effects ---
            foreach (Creature creature in _order)
            {
                if (!creature.IsAlive()) continue;

                var messages = creature.ProcessTurnEffects(isStartOfTurn: false);
                foreach (var msg in messages)
                {
                    Console.WriteLine(msg);
                }
            }

            // --- end battle detection ---
            // count living enemies
            int enemiesAlive = 0;
            foreach (Creature enemy in _enemies)
            {
                if(enemy.IsAlive())
                {
                    enemiesAlive++;
                }
            }
            // count living heroes
            int heroesAlive = 0;
            foreach (Creature hero in _heroes)
            {
                if (hero.IsAlive())
                {
                    heroesAlive++;
                }
            }
            // end logic
            if (heroesAlive == 0)
            {
                Console.WriteLine("You Lose.");
                battleEnd = true;
            }
            else if (enemiesAlive == 0)
            {
                Console.WriteLine("You Win!");
                battleEnd = true;
            }
        }
    }
    private void DisplayHealth()
    {
        int i = 1;
        Console.WriteLine("Heroes:");
        foreach (Creature hero in _heroes)
        {
            Console.WriteLine($"{i}. {hero.GetName()}: {hero.GetCurrentHealth()}");
            i++;
        }
        i = 1;
        Console.WriteLine("Enemies:");
        foreach (Creature enemy in _enemies)
        {
            Console.WriteLine($"{i}. {enemy.GetName()}: {enemy.GetCurrentHealth()}");
            i++;
        }
    }

    private void SelectTarget(Creature hero, List<Creature> enemies)
    {
        if (hero.GetSelectedMove().GetTargetType() == TargetType.Self ||
            hero.GetSelectedMove().GetTargetType() == TargetType.AllEnemies)
        {
            hero.SetTarget(hero); // Self-targeting or AOE doesn't need selection
            return;
        }

        if (enemies.Count() > 1)
        {
            Console.WriteLine($"Which enemy would you like {hero.GetName()} to attack?");
            hero.SetTarget(enemies[int.Parse(Console.ReadLine()) - 1]);
        }
        else
        {
            hero.SetTarget(enemies[0]);
        }
    }
}