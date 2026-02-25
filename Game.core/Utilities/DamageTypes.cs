using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Utilities
{
    public enum DamageType
    {
        Physical,
        Cold,
        Fire,
        Magick,
        Lightning,
        Chaos,
        Holy,
        Pure
    }

    public enum PhysicalSubtype
    {
        Standard,   // No modifier
        Strike,     // Axes (50%), Maces
        Slash,      // Swords, Curved Swords
        Pierce,     // Knives, Spears
        Crush       // Very large weapons
    }
}
