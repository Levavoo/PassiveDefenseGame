using Game.core.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Entities
{
    public class Entity
    {
        public int Id { get; }

        public bool IsMarkedForRemoval { get; private set; }

        public PositionComponent? Position { get; set; }

        private StatsComponent? _stats;
        public StatsComponent? Stats
        {
            get => _stats;
            set
            {
                _stats = value;

                if (_stats != null)
                {
                    _stats.OwnerId = Id;
                }
            }
        }

        public MovementComponent? Movement { get; set; }

        public Entity(int id)
        {
            Id = id;
        }

        public bool IsAlive => Stats?.IsAlive ?? false;

        public void MarkForRemoval()
        {
            IsMarkedForRemoval = true;
        }
    }
}
