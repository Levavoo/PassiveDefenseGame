using Game.core.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.StatusEffects
{
    public class StunEffect : StatusEffect
    {
        public StunEffect(StatsComponent owner, float duration)
            : base(owner, duration)
        {
        }

        public override void OnApply()
        {
            Owner.CancelWindUp();
            Owner.CancelRecovery();
        }
    }
}
