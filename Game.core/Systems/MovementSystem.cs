using Game.core.Components;
using Game.core.Entities;
using Game.core.Map;
using Game.core.Stats;
using Game.core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Systems
{
    public class MovementSystem
    {   

        public void Update(EntityManager entityManager, GridMap map, float deltaTime)
        {
            foreach (var entity in entityManager.ActiveEntities)
            {
                if (!entity.IsAlive ||
                    entity.Position == null ||
                    entity.Movement == null ||
                    entity.Stats == null)
                    continue;

                // Update movement cooldown timer
                entity.Movement.UpdateCooldown(deltaTime);

                if (!entity.Stats.CanMove)
                    continue;

                if (!entity.Movement.CanMove)
                    continue;

                var target = FindNearestEnemy(entity, entityManager);

                if (target == null || target.Position == null)
                    continue;

                // Range check respects footprint
                if (IsTouching(entity.Position.Value, target.Position.Value))
                    continue;

                TryMoveTowards(entity, target, map);

                // Use derived movement speed
                float movementSpeed =
                    entity.Stats.Stats.GetValue(StatType.MovementSpeed);

                entity.Movement.TriggerMovementCooldown(movementSpeed);
            }
        }

        private Entity? FindNearestEnemy(Entity entity, EntityManager manager)
        {
            Entity? nearest = null;
            float bestDist = float.MaxValue;

            foreach (var other in manager.ActiveEntities)
            {
                if (other == entity || !other.IsAlive || other.Position == null)
                    continue;

                int dx = Math.Abs(entity.Position!.Value.X - other.Position.Value.X);
                int dy = Math.Abs(entity.Position.Value.Y - other.Position.Value.Y);

                float dist = Math.Max(dx, dy);

                if (dist < bestDist)
                {
                    bestDist = dist;
                    nearest = other;
                }
            }

            return nearest;
        }

        private bool IsTouching(PositionComponent a, PositionComponent b)
        {
            int dx = Math.Abs(a.X - b.X);
            int dy = Math.Abs(a.Y - b.Y);

            int combinedRadius = a.Size + b.Size;

            return dx <= combinedRadius && dy <= combinedRadius;
        }

        private void TryMoveTowards(Entity entity, Entity target, GridMap map)
        {
            var current = entity.Position!.Value;
            var targetPos = target.Position!.Value;

            int dx = Math.Sign(targetPos.X - current.X);
            int dy = Math.Sign(targetPos.Y - current.Y);

            var newPos = new PositionComponent(
                current.X + dx,
                current.Y + dy,
                current.Size);

            map.Release(current);

            if (!map.CanPlace(newPos))
            {
                map.Occupy(current);
                return;
            }

            map.Occupy(newPos);
            entity.Position = newPos;

            Console.WriteLine(
                $"Tick Move: Entity {entity.Id} moved to ({newPos.X},{newPos.Y})");
        }
        
    }
}
