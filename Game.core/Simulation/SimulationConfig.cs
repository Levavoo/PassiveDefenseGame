using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Simulation
{
    public class SimulationConfig
    {
        public int MapWidth { get; init; } = 10;
        public int MapHeight { get; init; } = 10;

        public float FixedDeltaTime { get; init; } = 0.1f; // 100ms per tick

        public int RandomSeed { get; init; } = 12345;
    }
}
