using Game.core.Components;
using Game.core.Stats;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.StatusEffects
{
    public class SlowEffect : StatusEffect
    {
        private readonly float _slowPercent;

        public SlowEffect(
            StatsComponent owner,
            float duration,
            float slowPercent)
            : base(owner, duration)
        {
            _slowPercent = slowPercent;
        }

        public override void OnApply()
        {
            AddModifier(
                StatType.MovementSpeed,
                -_slowPercent,
                ModifierType.Percent);
        }
    }
}
