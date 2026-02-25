using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Simulation
{
    public class TimeManager
    {
        public float TimeScale { get; private set; } = 1f;

        public void SetTimeScale(float scale)
        {
            if (scale < 0f)
                scale = 0f;

            TimeScale = scale;
        }

        public float GetScaledDelta(float baseDelta)
        {
            return baseDelta * TimeScale;
        }
    }
}
