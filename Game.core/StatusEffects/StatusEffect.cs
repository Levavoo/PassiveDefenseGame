using Game.core.Components;
using Game.core.Stats;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.StatusEffects
{
    public abstract class StatusEffect
    {
        protected readonly StatsComponent Owner;

        private readonly float _duration;
        private float _remaining;

        private readonly List<StatModifier> _appliedModifiers = new();

        public bool IsExpired => _remaining <= 0f;

        protected StatusEffect(StatsComponent owner, float duration)
        {
            Owner = owner;
            _duration = duration;
            _remaining = duration;
        }

        public void Update(float deltaTime)
        {
            _remaining -= deltaTime;
            OnUpdate(deltaTime);

            if (IsExpired)
                RemoveAllModifiers();
        }

        public virtual void OnApply() { }
        protected virtual void OnUpdate(float deltaTime) { }
        public virtual void OnExpire() { }

        protected void AddModifier(StatType type, float value, ModifierType modifierType)
        {
            var modifier = new StatModifier(type, value, modifierType);
            Owner.Stats.GetStat(type).AddModifier(modifier);
            _appliedModifiers.Add(modifier);
        }

        private void RemoveAllModifiers()
        {
            foreach (var modifier in _appliedModifiers)
            {
                Owner.Stats.GetStat(modifier.StatType)
                    .RemoveModifier(modifier);
            }

            _appliedModifiers.Clear();
            OnExpire();
        }
    }
}
