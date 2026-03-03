using Game.core.Components;
using Game.core.Simulation;

namespace Game.DebugRunner;

public static class MovementTestRunner
{
    public static void Run()
    {
        var engine = new SimulationEngine(new SimulationConfig
        {
            MapWidth = 20,
            MapHeight = 20,
            FixedDeltaTime = 0.1f,
            RandomSeed = 1
        });

        var hero = engine.EntityManager.CreateEntity();
        hero.Position = new PositionComponent(2, 2, 3);
        engine.Map.Occupy(hero.Position.Value);

        hero.Stats = new StatsComponent(
          
            100,
            
            0, 0);

        hero.Movement = new MovementComponent();  // fast mover

        var dummy = engine.EntityManager.CreateEntity();
        dummy.Position = new PositionComponent(15, 15, 3);
        engine.Map.Occupy(dummy.Position.Value);

        dummy.Stats = new StatsComponent(
            
            1000, 0,
            0);

        dummy.Movement = new MovementComponent(); 

        Console.WriteLine("=== MOVEMENT TEST ===");
        engine.RunTicksRealTime(200, 10);
        Console.WriteLine("=== END ===");
    }
}