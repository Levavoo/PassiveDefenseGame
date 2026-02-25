using Game.core.Entities;
using Game.core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Systems
{


    public class CombatSystem
    {
        public void Update(EntityManager entityManager, float deltaTime)
        {
            foreach (var attacker in entityManager.ActiveEntities)
            {
                if (!attacker.IsAlive || attacker.Position == null || attacker.Stats == null)
                    continue;

                var stats = attacker.Stats;

                stats.UpdateCombatTimers(deltaTime);

                var target = FindTargetInRange(attacker, entityManager, 1);

                if (target == null || target.Stats == null)
                    continue;

                // Start wind-up
                if (stats.CanStartAttack)
                {
                    stats.StartWindUp();
                    Console.WriteLine($"Entity {attacker.Id} begins wind-up");
                    continue;
                }

                // Apply damage after wind-up finishes
                if (stats.CurrentAttackState == AttackState.Ready &&
                    stats.AttackCooldownRemaining <= 0f)
                {
                    float damage = stats.BaseAttackPower;

                    target.Stats.TakeDamage(damage, DamageType.Physical);

                    stats.TriggerAttackCooldown();

                    Console.WriteLine(
                        $"Impact: Entity {attacker.Id} hits Entity {target.Id} for {damage}. Target HP: {target.Stats.CurrentHP}");
                }
            }
        }

        private Entity? FindTargetInRange(Entity attacker, EntityManager manager, int meleeRange)
        {
            foreach (var other in manager.ActiveEntities)
            {
                if (other == attacker || !other.IsAlive || other.Position == null)
                    continue;

                if (SpatialUtility.IsInRange(
                        attacker.Position!.Value,
                        other.Position.Value,
                        meleeRange))
                {
                    return other;
                }
            }

            return null;
        }
    }
}
