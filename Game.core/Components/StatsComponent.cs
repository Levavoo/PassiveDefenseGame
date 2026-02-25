using System;
using System.Collections.Generic;
using System.Text;
using Game.core.Utilities;

namespace Game.core.Components
{
    public class StatsComponent
    {
        // ===== Attributes =====
        public Attributes Attributes { get; set; }

        // ===== Base Resources =====
        public float BaseMaxHP { get; set; }
        public float BaseHPRegen { get; set; }

        public float BaseMaxMP { get; set; }
        public float BaseMPRegen { get; set; }

        // ===== Combat Core =====
        public float BaseAttackPower { get; set; }
        public float AttackSpeed { get; set; }
        public float MovementSpeed { get; set; }
        public float AttackCooldownRemaining { get; private set; }
        public AttackState CurrentAttackState { get; private set; } = AttackState.Ready;
        public float AttackWindUpDuration { get; set; } = 0.2f; // default 200ms
        private float _windUpRemaining;

        // ===== Resistances =====
        public float PhysicalResistance { get; set; }
        public float FireResistance { get; set; }
        public float ColdResistance { get; set; }
        public float LightningResistance { get; set; }
        public float MagickResistance { get; set; }
        public float ChaosResistance { get; set; }
        public float HolyResistance { get; set; }

        // ===== Runtime State =====
        public float CurrentHP { get; private set; }
        public float CurrentMP { get; private set; }

        public StatsComponent(
            Attributes attributes,
            float baseMaxHp,
            float baseHpRegen,
            float baseMaxMp,
            float baseMpRegen,
            float baseAttackPower,
            float attackSpeed
            )
        {
            Attributes = attributes;

            BaseMaxHP = baseMaxHp;
            BaseHPRegen = baseHpRegen;

            BaseMaxMP = baseMaxMp;
            BaseMPRegen = baseMpRegen;

            BaseAttackPower = baseAttackPower;
            AttackSpeed = attackSpeed;

            CurrentHP = baseMaxHp;
            CurrentMP = baseMaxMp;
        }

        public bool IsAlive => CurrentHP > 0f;

        public void TakeDamage(float amount, DamageType damageType)
        {
            if (amount <= 0f)
                return;

            float mitigated = ApplyMitigation(amount, damageType);

            CurrentHP -= mitigated;

            if (CurrentHP < 0f)
                CurrentHP = 0f;
        }

        private float ApplyMitigation(float amount, DamageType damageType)
        {
            if (damageType == DamageType.Pure)
                return amount;

            float resistance = damageType switch
            {
                DamageType.Physical => PhysicalResistance,
                DamageType.Fire => FireResistance,
                DamageType.Cold => ColdResistance,
                DamageType.Lightning => LightningResistance,
                DamageType.Magick => MagickResistance,
                DamageType.Chaos => ChaosResistance,
                DamageType.Holy => HolyResistance,
                _ => 0f
            };

            // Simple mitigation formula (temporary for V1)
            // Can be replaced later with diminishing returns.
            float reduced = amount * (1f - resistance);

            if (reduced < 0f)
                reduced = 0f;

            return reduced;
        }

        public void Regenerate(float deltaTime)
        {
            if (!IsAlive)
                return;

            CurrentHP = MathF.Min(BaseMaxHP, CurrentHP + BaseHPRegen * deltaTime);
            CurrentMP = MathF.Min(BaseMaxMP, CurrentMP + BaseMPRegen * deltaTime);
        }

        public bool UpdateCombatTimers(float deltaTime)
        {
            // returns true if wind-up finished this tick

            if (AttackCooldownRemaining > 0f)
            {
                AttackCooldownRemaining -= deltaTime;

                if (AttackCooldownRemaining < 0f)
                    AttackCooldownRemaining = 0f;
            }

            if (CurrentAttackState == AttackState.WindingUp)
            {
                _windUpRemaining -= deltaTime;

                if (_windUpRemaining <= 0f)
                {
                    _windUpRemaining = 0f;
                    CurrentAttackState = AttackState.Ready;

                    return true; // wind-up just completed
                }
            }

            return false;
        }



        public bool CanStartAttack =>
             AttackCooldownRemaining <= 0f &&
             CurrentAttackState == AttackState.Ready;

        public void StartWindUp()
        {
            CurrentAttackState = AttackState.WindingUp;
            _windUpRemaining = AttackWindUpDuration;
        }

        public bool IsWindUpComplete =>
            CurrentAttackState == AttackState.Ready &&
            AttackCooldownRemaining <= 0f;

        public void TriggerAttackCooldown()
        {
            if (AttackSpeed <= 0f)
                return;

            AttackCooldownRemaining = 1f / AttackSpeed;
        }
    }
}
