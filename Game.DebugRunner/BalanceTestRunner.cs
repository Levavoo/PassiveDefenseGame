using Game.core.Components;
using Game.core.Simulation;
using Game.core.Stats;

namespace Game.DebugRunner;

public static class BalanceTestRunner
{
    public static void Run()
    {
        var engine = new SimulationEngine(new SimulationConfig
        {
            MapWidth = 10,
            MapHeight = 10,
            FixedDeltaTime = 0.1f,
            RandomSeed = 1
        });

        var hero = engine.EntityManager.CreateEntity();
        hero.Position = new PositionComponent(2, 2, 3);
        engine.Map.Occupy(hero.Position.Value);

        hero.Stats = new StatsComponent(
                300,
                
                30, 1.5f);

        hero.Stats.Stats
        .GetStat(StatType.MaxBalance)
        .SetBase(200f);

        hero.Stats.RestoreFullBalance();


        hero.Movement = new MovementComponent();

        var monster = engine.EntityManager.CreateEntity();
        monster.Position = new PositionComponent(6, 6, 3);
        engine.Map.Occupy(monster.Position.Value);

        monster.Stats = new StatsComponent(
            400,
            
            40, 1f);

        monster.Stats.Stats
        .GetStat(StatType.MaxBalance)
        .SetBase(50f);
        monster.Stats.RestoreFullBalance();
        monster.Movement = new MovementComponent();

        Console.WriteLine("=== BALANCE TEST ===");
        engine.RunTicksRealTime(200, 10);
        Console.WriteLine("=== END ===");
    }
}