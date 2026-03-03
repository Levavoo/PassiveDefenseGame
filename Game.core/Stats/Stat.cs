using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Stats
{
    public class Stat
    {
        public float BaseValue { get; private set; }

        private readonly List<StatModifier> _modifiers = new();

        public Stat(float baseValue)
        {
            BaseValue = baseValue;
        }

        public void SetBase(float value)
        {
            BaseValue = value;
        }

        public void AddModifier(StatModifier modifier)
        {
            _modifiers.Add(modifier);
        }

        public void RemoveModifier(StatModifier modifier)
        {
            _modifiers.Remove(modifier);
        }

        public float GetFinalValue()
        {
            float flat = _modifiers
                .Where(m => m.ModifierType == ModifierType.Flat)
                .Sum(m => m.Value);

            float percent = _modifiers
                .Where(m => m.ModifierType == ModifierType.Percent)
                .Sum(m => m.Value);

            return (BaseValue + flat) * (1f + percent);
        }
    }
}
