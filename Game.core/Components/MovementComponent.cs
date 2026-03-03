using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Components
{
    public class MovementComponent
    {
        private float _cooldownRemaining;

        public bool CanMove => _cooldownRemaining <= 0f;

        public void UpdateCooldown(float deltaTime)
        {
            if (_cooldownRemaining <= 0f)
                return;

            _cooldownRemaining -= deltaTime;
            if (_cooldownRemaining < 0f)
                _cooldownRemaining = 0f;
        }

        public void TriggerMovementCooldown(float movementSpeed)
        {
            if (movementSpeed <= 0f)
            {
                // effectively immobilized until speed becomes > 0 again
                _cooldownRemaining = float.PositiveInfinity;
                return;
            }

            _cooldownRemaining = 1f / movementSpeed;
        }
    }
}
