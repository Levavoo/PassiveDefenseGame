using Game.core.Components;
using Game.core.Simulation;

namespace Game.DebugRunner;

public static class CombatSpeedTestRunner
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

        var fast = engine.EntityManager.CreateEntity();
        fast.Position = new PositionComponent(2, 2, 3);
        engine.Map.Occupy(fast.Position.Value);

        fast.Stats = new StatsComponent(
            300,
            
            20, 2f); // 2 attacks/sec

        fast.Movement = new MovementComponent();

        var slow = engine.EntityManager.CreateEntity();
        slow.Position = new PositionComponent(6, 6, 3);
        engine.Map.Occupy(slow.Position.Value);

        slow.Stats = new StatsComponent(
            300, 
            
            40, 1f); // 1 attack/sec

        slow.Movement = new MovementComponent();

        Console.WriteLine("=== COMBAT SPEED TEST ===");
        engine.RunTicksRealTime(200, 10);
        Console.WriteLine("=== END ===");
    }
}