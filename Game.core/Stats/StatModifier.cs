using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Stats
{
    public enum ModifierType
    {
        Flat,
        Percent
    }

    public class StatModifier
    {
        public StatType StatType { get; }
        public float Value { get; }
        public ModifierType ModifierType { get; }

        public StatModifier(
            StatType statType,
            float value,
            ModifierType modifierType)
        {
            StatType = statType;
            Value = value;
            ModifierType = modifierType;
        }
    }
}
