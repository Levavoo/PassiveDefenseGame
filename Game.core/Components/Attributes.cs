using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Components
{
    public struct Attributes
    {
        public int Strength { get; set; }
        public int Agility { get; set; }
        public int Intelligence { get; set; }
        public int Faith { get; set; }
        public int Vitality { get; set; }
        public int Wisdom { get; set; }

        public Attributes(
            int strength,
            int agility,
            int intelligence,
            int faith,
            int vitality,
            int wisdom)
        {
            Strength = strength;
            Agility = agility;
            Intelligence = intelligence;
            Faith = faith;
            Vitality = vitality;
            Wisdom = wisdom;
        }
    }
}
