using Game.core.Components;
using Game.core.Simulation;
using Game.core.Stats;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.DebugRunner
{
    public static class DefenceTestRunner
    {
        public static void Run()
        {
            Console.WriteLine("=== DEFENCE TEST START ===");

            TestSingleTarget(defence: 0f);
            Console.WriteLine();
            TestSingleTarget(defence: 200f);

            Console.WriteLine("=== DEFENCE TEST END ===");
        }

        private static void TestSingleTarget(float defence)
        {
            var engine = new SimulationEngine(new SimulationConfig
            {
                MapWidth = 6,
                MapHeight = 6,
                FixedDeltaTime = 0.1f,
                RandomSeed = 1
            });

            var attacker = engine.EntityManager.CreateEntity();
            attacker.Position = new PositionComponent(2, 2, 3);
            engine.Map.Occupy(attacker.Position.Value);

            attacker.Stats = new StatsComponent(
                1000,
                
                100, 1f);

            attacker.Movement = new MovementComponent();

            var target = engine.EntityManager.CreateEntity();
            target.Position = new PositionComponent(4, 4, 3);
            engine.Map.Occupy(target.Position.Value);

            target.Stats = new StatsComponent(
                500, 0, 0
                
                );

            
            target.Stats.Stats
               .GetStat(StatType.Defence)
               .SetBase(defence);
            target.Movement = new MovementComponent();

            Console.WriteLine($"--- Target Defence: {defence} ---");

            engine.RunTicksRealTime(200, 10);

            Console.WriteLine($"Remaining HP: {target.Stats.CurrentHP}");
        }
    }
}