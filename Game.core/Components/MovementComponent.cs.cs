using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Components
{
    public class MovementComponent
    {
        public float MovementSpeed { get; set; }

        public float MovementCooldownRemaining { get; private set; }

        public MovementComponent(float movementSpeed)
        {
            MovementSpeed = movementSpeed;
        }

        public void UpdateCooldown(float deltaTime)
        {
            if (MovementCooldownRemaining > 0f)
                MovementCooldownRemaining -= deltaTime;

            if (MovementCooldownRemaining < 0f)
                MovementCooldownRemaining = 0f;
        }

        public bool CanMove => MovementCooldownRemaining <= 0f;

        public void TriggerMovementCooldown()
        {
            if (MovementSpeed <= 0f)
                return;

            MovementCooldownRemaining = 1f / MovementSpeed;
        }
    }
}
