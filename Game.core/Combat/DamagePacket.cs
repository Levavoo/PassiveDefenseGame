using Game.core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Combat
{
    public struct DamagePacket
    {
        public float HpDamage;
        public float BalanceDamage;
        public DamageType Type;

        public int SourceId;
        public int TargetId;

        public DamagePacket(
            float hpDamage,
            float balanceDamage,
            DamageType type,
            int sourceId,
            int targetId)
        {
            HpDamage = hpDamage;
            BalanceDamage = balanceDamage;
            Type = type;
            SourceId = sourceId;
            TargetId = targetId;
        }
    }
}
