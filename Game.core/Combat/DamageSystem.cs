using Game.core.Components;
using Game.core.Stats;
using Game.core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Combat
{
    public class DamageSystem
    {
        public DamageResult ResolveDamage(
            StatsComponent target,
            DamagePacket packet)
        {
            float hp = packet.HpDamage;
            float balance = packet.BalanceDamage;

            if (packet.Type == DamageType.Pure)
                return Apply(target, hp, balance);

            if (packet.Type == DamageType.Physical)
            {
                float defence = target.Stats.GetValue(StatType.Defence);

                float armourMultiplier =
                    100f / (100f + MathF.Max(0f, defence));

                hp *= armourMultiplier;

                float physRes =
                    target.Stats.GetValue(StatType.PhysicalResistance);

                hp *= (1f - physRes);
            }
            else
            {
                float resistance = packet.Type switch
                {
                    DamageType.Fire =>
                        target.Stats.GetValue(StatType.FireResistance),
                    DamageType.Cold =>
                        target.Stats.GetValue(StatType.ColdResistance),
                    DamageType.Lightning =>
                        target.Stats.GetValue(StatType.LightningResistance),
                    DamageType.Magick =>
                        target.Stats.GetValue(StatType.MagickResistance),
                    DamageType.Chaos =>
                        target.Stats.GetValue(StatType.ChaosResistance),
                    DamageType.Holy =>
                        target.Stats.GetValue(StatType.HolyResistance),
                    _ => 0f
                };

                hp *= (1f - resistance);
            }

            return Apply(target, hp, balance);
        }

        private DamageResult Apply(
            StatsComponent target,
            float hp,
            float balance)
        {
            target.ApplyResolvedHpDamage(hp);

            bool stagger =
                target.ApplyResolvedBalanceDamage(balance);

            return new DamageResult(hp, balance, stagger);
        }
    }
}
