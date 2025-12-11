using System;
using System.Numerics;
using Raylib_cs;

class Program
{
    static void Main(string[] args)
    {
        // Basic attack
        Move punch = new Move("Punch", 40, 100f, TargetType.SingleEnemy,
                               new List<MoveEffect> { new DamageEffect() });
        // Attack with burn chance
        Move ember = new Move("Ember", 40, 100f, TargetType.SingleEnemy,
                              new List<MoveEffect> {
                                  new DamageEffect(),
                                  new ApplyStatusEffect(StatusType.Burn, 5, 0,
                                                       EffectTiming.AfterDamage, 0.3f)
                              });
        // Stat buff move (status-only, no damage)
        Move swordsDance = new Move("Swords Dance", 0, 100f, TargetType.Self,
                                    new List<MoveEffect> {
                                        new ApplyStatModifierEffect(StatType.Attack, 2, -1, true)
                                    });
        // AOE move
        Move earthquake = new Move("Earthquake", 100, 100f, TargetType.AllEnemies,
                                  new List<MoveEffect> { new DamageEffect() });
        // Healing move
        Move recover = new Move("Recover", 0, 100f, TargetType.Self,
                               new List<MoveEffect> {
                                   new HealEffect(amount: 50, isPercentage: true, healsSelf: true)
                               });
        // Poison move
        Move poisonSting = new Move("Poison Sting", 30, 100f, TargetType.SingleEnemy,
                                   new List<MoveEffect> {
                                       new DamageEffect(),
                                       new ApplyStatusEffect(StatusType.Poison, 3, 5,
                                                            EffectTiming.AfterDamage, 0.5f)
                                   });

        // Create move lists for different creatures
        List<Move> knightMoves = new List<Move>([punch, swordsDance, recover, earthquake]);
        List<Move> wizardMoves = new List<Move>([ember, poisonSting, punch, recover]);
        List<Move> rogueMoves = new List<Move>([punch, punch, punch, punch]);
        List<Move> rangerMoves = new List<Move>([punch, punch, punch, punch]);

        // Create creatures
        Creature creature1 = new Creature("Knight", 55, 45, 50, 25, 10, 15, 0, 10, knightMoves, true, "sprites/knight.png");
        Creature creature2 = new Creature("Pyromancer", 35, 40, 20, 40, 15, 50, 0, 10, wizardMoves, true, "sprites/wizard1a.png");
        Creature creature3 = new Creature("Shadow Blade", 40, 45, 25, 55, 25, 10, 0, 10, rogueMoves, true, "sprites/rogue1a.png");
        Creature creature4 = new Creature("Dragon Tamer", 45, 50, 30, 50, 15, 10, 0, 10, rangerMoves, true, "sprites/ranger2a.png");

        List<Creature> heroes = new List<Creature>([creature1, creature2]);
        List<Creature> enemies = new List<Creature>([creature3, creature4]);

        // initialize Raylib window and scene manager
        Raylib.InitWindow(800, 600, "Mythros: Hollow Recall");
        Image icon = Raylib.LoadImage("other/icon.png");
        Raylib.SetWindowIcon(icon);
        Raylib.UnloadImage(icon);
        SceneManager sceneManager = new SceneManager();

        // Create Title Scene
        Text titleText = new Text(200,100,500,50,"Mythros: Hollow Recall", 40);
        Button startGame = new Button(400,200,150,50,"Start Game","start");
        Button options = new Button(400,275,150,50,"Options","options");
        Button achievements = new Button(400,350,150,50,"Achievements","achievements");
        Button extras = new Button(400,425,150,50,"Extras","extras");
        Button quitGame = new Button(400,500,150,50,"Quit Game","quit");
        List<Asset> titleAssets = new List<Asset>([titleText,startGame,options,achievements,extras,quitGame]);
        Scene titleScene = new Scene(titleAssets);

        // Create Saves scene
        titleText = new Text(200,100,500,50,"Select Game", 40);
        Button game1 = new Button(400,200,150,50,"Test Battle","g1");
        Button game2 = new Button(400,275,150,50,"New Game","g2");
        Button game3 = new Button(400,350,150,50,"New Game","g3");
        Button game4 = new Button(400,425,150,50,"New Game","g4");
        Button back = new Button(400,500,150,50,"Back","back");
        List<Asset> savesAssets = new List<Asset>([game1,game2,game3,game4,back]);
        Scene savesScene = new Scene(savesAssets);

        // create battle and battle scene
        Battle battle = new Battle(heroes, enemies);
        Scene battleScene = battle.GetScene();

        // Register scenes and set initial scene
        sceneManager.AddScene("title", titleScene);
        sceneManager.AddScene("saves", savesScene);
        sceneManager.AddScene("battle", battleScene);
        sceneManager.ChangeScene("title");

        float lastFrameTime = 0f;

        while (!Raylib.WindowShouldClose())
        {
            // Calculate delta time
            float currentTime = (float)Raylib.GetTime();
            float deltaTime = currentTime - lastFrameTime;
            lastFrameTime = currentTime;

            // Update and handle input
            sceneManager.Update();
            sceneManager.HandleInput();

            // Update battle if active
            if (sceneManager.GetCurrentSceneName() == "battle")
            {
                battle.Update(deltaTime);
            }

            switch (sceneManager.GetCurrentScene().GetClickedButtonId())
            {
                case "start":
                    sceneManager.ChangeScene("saves");
                    break;
                case "back":
                    sceneManager.ChangeScene("title");
                    break;
                case "g1":
                    sceneManager.ChangeScene("battle");
                    //battle.RunBattle();
                    break;
                case "quit":
                    Raylib.CloseWindow();
                    break;
            }
            
            // Render
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.DarkGray);
            sceneManager.Render();
            Raylib.EndDrawing();
        }

        // Cleanup
        Scene currentScene = sceneManager.GetCurrentScene();
        if (currentScene != null)
        {
            currentScene.UnloadAssets();
        }
        Raylib.CloseWindow();
    }
}