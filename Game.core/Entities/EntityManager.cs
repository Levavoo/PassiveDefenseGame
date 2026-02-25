using System;
using System.Collections.Generic;
using System.Text;
using Game.core.Components;

namespace Game.core.Entities
{
    public class EntityManager
    {
        private readonly Dictionary<int, Entity> _entities = new();
        private readonly List<Entity> _activeEntities = new();
        private readonly List<Entity> _removalBuffer = new();

        private int _nextId = 1;

        public IReadOnlyList<Entity> ActiveEntities => _activeEntities;

        public Entity CreateEntity()
        {
            var entity = new Entity(_nextId++);
            _entities.Add(entity.Id, entity);
            _activeEntities.Add(entity);
            return entity;
        }

        public bool TryGetEntity(int id, out Entity? entity)
        {
            return _entities.TryGetValue(id, out entity);
        }

        public void MarkForRemoval(Entity entity)
        {
            if (!_removalBuffer.Contains(entity))
            {
                _removalBuffer.Add(entity);
            }
        }

        public void CleanupRemoved()
        {
            if (_removalBuffer.Count == 0)
                return;

            foreach (var entity in _removalBuffer)
            {
                _entities.Remove(entity.Id);
                _activeEntities.Remove(entity);
            }

            _removalBuffer.Clear();
        }

        public void Clear()
        {
            _entities.Clear();
            _activeEntities.Clear();
            _removalBuffer.Clear();
            _nextId = 1;
        }
    }
}
