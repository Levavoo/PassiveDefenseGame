using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Combat
{
    public struct DamageResult
    {
        public float FinalHpDamage;
        public float FinalBalanceDamage;
        public bool TriggeredStagger;

        public DamageResult(float hp, float balance, bool stagger)
        {
            FinalHpDamage = hp;
            FinalBalanceDamage = balance;
            TriggeredStagger = stagger;
        }
    }
}
