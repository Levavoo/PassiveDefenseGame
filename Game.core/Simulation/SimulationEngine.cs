using Game.core.Entities;
using Game.core.Map;
using Game.core.Systems;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Simulation
{
    public class SimulationEngine
    {
        private readonly MovementSystem _movementSystem;
        private readonly CombatSystem _combatSystem;
        public SimulationConfig Config { get; }
        public EntityManager EntityManager { get; }
        public GridMap Map { get; }
        public TimeManager Time { get; }

        private int _currentTick;

        public SimulationEngine(SimulationConfig config)
        {
            Config = config;

            EntityManager = new EntityManager();
            Map = new GridMap(config.MapWidth, config.MapHeight);
            Time = new TimeManager();
            _movementSystem = new MovementSystem();
            _combatSystem = new CombatSystem();
            _currentTick = 0;
        }

        public int CurrentTick => _currentTick;

        public void RunTicks(int tickCount)
        {
            for (int i = 0; i < tickCount; i++)
            {
                Update();
            }
        }

        public void Update()
        {
            float deltaTime = Time.GetScaledDelta(Config.FixedDeltaTime);

            if (deltaTime <= 0f)
                return;

            _currentTick++;

            _movementSystem.Update(EntityManager, Map, deltaTime);
            _combatSystem.Update(EntityManager, deltaTime);

            foreach (var entity in EntityManager.ActiveEntities)
            {
                if (entity.Stats != null && entity.IsAlive)
                    entity.Stats.Regenerate(deltaTime);

                if (!entity.IsAlive)
                    EntityManager.MarkForRemoval(entity);
            }

            EntityManager.CleanupRemoved();

            foreach (var entity in EntityManager.ActiveEntities)
            {
                if (entity.Stats != null && entity.IsAlive)
                {
                    entity.Stats.Regenerate(deltaTime);
                }

                if (!entity.IsAlive)
                {
                    EntityManager.MarkForRemoval(entity);
                }
            }

            EntityManager.CleanupRemoved();
        }
    }
}
