using Game.core.Stats;
using Game.core.StatusEffects;
using Game.core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Components
{
    public class StatsComponent
    {
        // ================== IDENTITY ==================
        public int OwnerId { get; set; }

        // ================== STAT SYSTEM ==================
        public StatCollection Stats { get; } = new();

        // ================== RUNTIME RESOURCES ==================
        public float CurrentHP { get; private set; }
        public float CurrentMP { get; private set; }
        public float CurrentBalance { get; private set; }

        private float _balanceRegenDelayRemaining;

        public bool IsAlive => CurrentHP > 0f;

        // ================== ATTACK STATE ==================
        public AttackState CurrentAttackState { get; private set; } = AttackState.Ready;

        public float AttackCooldownRemaining { get; private set; }

        public float AttackWindUpDuration { get; set; } = 0.2f;
        public float AttackRecoveryDuration { get; set; } = 0.2f;

        private float _windUpRemaining;
        private float _recoveryRemaining;

        // ================== STATUS EFFECTS ==================
        private readonly List<StatusEffect> _activeEffects = new();
        public IReadOnlyList<StatusEffect> ActiveEffects => _activeEffects;

        // ================== CONSTRUCTOR ==================
        public StatsComponent(
                float baseMaxHp,
                float baseAttackPower,
                float baseAttackSpeed)
        {
            InitializePrimaryStats(
                baseMaxHp,
                baseAttackPower,
                baseAttackSpeed);

            InitializeSecondaryStats();

            CurrentHP = Stats.GetValue(StatType.MaxHP);
            CurrentMP = Stats.GetValue(StatType.MaxMP);
            CurrentBalance = Stats.GetValue(StatType.MaxBalance);
        }
        private void InitializePrimaryStats(
            float maxHp,
            float attackPower,
            float attackSpeed)
        {
            Stats.AddStat(StatType.MaxHP, maxHp);
            Stats.AddStat(StatType.AttackPower, attackPower);
            Stats.AddStat(StatType.AttackSpeed, attackSpeed);

            // MaxBalance default = 100 (can be overridden)
            Stats.AddStat(StatType.MaxBalance, 100f);
        }
        private void InitializeSecondaryStats()
        {
            Stats.AddStat(StatType.HPRegen, 0f);
            Stats.AddStat(StatType.MaxMP, 0f);
            Stats.AddStat(StatType.MPRegen, 0f);

            Stats.AddStat(StatType.MovementSpeed, 1f);

            Stats.AddStat(StatType.Defence, 0f);

            Stats.AddStat(StatType.PhysicalResistance, 0f);
            Stats.AddStat(StatType.FireResistance, 0f);
            Stats.AddStat(StatType.ColdResistance, 0f);
            Stats.AddStat(StatType.LightningResistance, 0f);
            Stats.AddStat(StatType.MagickResistance, 0f);
            Stats.AddStat(StatType.ChaosResistance, 0f);
            Stats.AddStat(StatType.HolyResistance, 0f);
        }
        // ================== CAPABILITIES ==================
        public bool IsStunned => HasEffect<StunEffect>();

        public bool CanMove =>
            !IsStunned &&
            CurrentAttackState != AttackState.WindingUp &&
            CurrentAttackState != AttackState.Recovering;

        public bool CanStartAttack =>
            !IsStunned &&
            CurrentAttackState == AttackState.Ready &&
            AttackCooldownRemaining <= 0f;

        public bool CanContinueWindUp =>
            !IsStunned &&
            CurrentAttackState == AttackState.WindingUp;

        // ================== EFFECT SYSTEM ==================
        public void AddEffect(StatusEffect effect)
        {
            effect.OnApply();
            _activeEffects.Add(effect);
        }

        public bool HasEffect<T>() where T : StatusEffect
        {
            return _activeEffects.Any(e => e is T && !e.IsExpired);
        }

        // ================== ATTACK FLOW ==================
        public void StartWindUp()
        {
            CurrentAttackState = AttackState.WindingUp;
            _windUpRemaining = AttackWindUpDuration;
        }

        public void CancelWindUp()
        {
            if (CurrentAttackState == AttackState.WindingUp)
            {
                CurrentAttackState = AttackState.Ready;
                _windUpRemaining = 0f;
            }
        }

        public void CancelRecovery()
        {
            if (CurrentAttackState == AttackState.Recovering)
            {
                CurrentAttackState = AttackState.Ready;
                _recoveryRemaining = 0f;
            }
        }

        private void StartRecovery()
        {
            CurrentAttackState = AttackState.Recovering;
            _recoveryRemaining = AttackRecoveryDuration;
        }

        public void TriggerAttackCooldown()
        {
            float attackSpeed = Stats.GetValue(StatType.AttackSpeed);
            if (attackSpeed <= 0f)
                return;

            AttackCooldownRemaining = 1f / attackSpeed;
        }

        public bool UpdateCombatTimers(float deltaTime)
        {
            // Update effects
            for (int i = _activeEffects.Count - 1; i >= 0; i--)
            {
                var effect = _activeEffects[i];
                effect.Update(deltaTime);

                if (effect.IsExpired)
                {
                    effect.OnExpire();
                    _activeEffects.RemoveAt(i);
                }
            }

            // Balance regen delay
            if (_balanceRegenDelayRemaining > 0f)
            {
                _balanceRegenDelayRemaining -= deltaTime;
            }
            else
            {
                float maxBalance = Stats.GetValue(StatType.MaxBalance);
                float regen = maxBalance * 0.2f * deltaTime;
                CurrentBalance = MathF.Min(maxBalance, CurrentBalance + regen);
            }

            // Cooldown
            if (!IsStunned && AttackCooldownRemaining > 0f)
            {
                AttackCooldownRemaining -= deltaTime;
                if (AttackCooldownRemaining < 0f)
                    AttackCooldownRemaining = 0f;
            }

            // WindUp
            if (CanContinueWindUp)
            {
                _windUpRemaining -= deltaTime;
                if (_windUpRemaining <= 0f)
                {
                    _windUpRemaining = 0f;
                    StartRecovery();
                    return true;
                }
            }

            // Recovery
            if (CurrentAttackState == AttackState.Recovering)
            {
                _recoveryRemaining -= deltaTime;
                if (_recoveryRemaining <= 0f)
                {
                    CurrentAttackState = AttackState.Ready;
                }
            }

            return false;
        }

        // ================== DAMAGE APPLICATION ==================
        public void ApplyResolvedHpDamage(float amount)
        {
            if (!IsAlive || amount <= 0f)
                return;

            CurrentHP -= amount;
            if (CurrentHP < 0f)
                CurrentHP = 0f;
        }

        public bool ApplyResolvedBalanceDamage(float amount)
        {
            if (amount <= 0f || IsStunned)
                return false;

            CurrentBalance -= amount;
            _balanceRegenDelayRemaining = 3f;

            if (CurrentBalance <= 0f)
            {
                float maxBalance = Stats.GetValue(StatType.MaxBalance);
                float overkill = -CurrentBalance;
                float ratio = overkill / maxBalance;

                float duration = 0.3f + ratio * 0.7f;

                Console.WriteLine(
                    $"Entity {OwnerId} STAGGER TRIGGERED! Duration: {duration:0.00}s");

                AddEffect(new StunEffect(this, duration));

                CurrentBalance = maxBalance;
                return true;
            }

            return false;
        }

        // ================== REGEN ==================
        public void Regenerate(float deltaTime)
        {
            if (!IsAlive)
                return;

            float maxHp = Stats.GetValue(StatType.MaxHP);
            float hpRegen = Stats.GetValue(StatType.HPRegen);
            float maxMp = Stats.GetValue(StatType.MaxMP);
            float mpRegen = Stats.GetValue(StatType.MPRegen);

            CurrentHP = MathF.Min(maxHp, CurrentHP + hpRegen * deltaTime);
            CurrentMP = MathF.Min(maxMp, CurrentMP + mpRegen * deltaTime);
        }


        public void SetMaxBalance(float max)
        {
            if (max <= 0f) max = 1f;

            Stats.GetStat(StatType.MaxBalance).SetBase(max);

            // clamp current to new max (don’t automatically refill unless you want to)
            CurrentBalance = MathF.Min(CurrentBalance, max);
        }

        public void RestoreFullBalance()
        {
            CurrentBalance = Stats.GetValue(StatType.MaxBalance);
        }

    }


}
