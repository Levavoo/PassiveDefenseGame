using Game.core.Combat;
using Game.core.Entities;
using Game.core.Stats;
using Game.core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Systems
{


    public class CombatSystem
    {
        private readonly DamageSystem _damageSystem = new();
        public void Update(EntityManager entityManager, float deltaTime)
        {

            foreach (var attacker in entityManager.ActiveEntities)
            {
                if (!attacker.IsAlive ||
                    attacker.Position == null ||
                    attacker.Stats == null)
                    continue;

                var stats = attacker.Stats;

                var target = FindTargetInRange(attacker, entityManager, 1);

                bool windUpFinished = stats.UpdateCombatTimers(deltaTime);

                // Impact moment
                if (windUpFinished && target != null && target.Stats != null)
                {
                    float attackPower =
                        attacker.Stats.Stats.GetValue(StatType.AttackPower);

                    var packet = new DamagePacket(
                        hpDamage: attackPower,
                        balanceDamage: attackPower * 0.5f,
                        type: DamageType.Physical,
                        sourceId: attacker.Id,
                        targetId: target.Id);

                    var result =
                        _damageSystem.ResolveDamage(target.Stats, packet);

                    Console.WriteLine(
                        $"Impact: Entity {attacker.Id} hits Entity {target.Id} " +
                        $"for {result.FinalHpDamage:0.##}. Target HP: {target.Stats.CurrentHP:0.##}");

                    stats.TriggerAttackCooldown();

                    Console.WriteLine(
                        $"Impact: Entity {attacker.Id} hits Entity {target.Id} " +
                        $"for {result.FinalHpDamage:0.##}. " +
                        $"Target HP: {target.Stats.CurrentHP:0.##}");
                }

                // Start wind-up
                if (target != null && stats.CanStartAttack)
                {
                    stats.StartWindUp();
                    Console.WriteLine($"Entity {attacker.Id} begins wind-up");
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
