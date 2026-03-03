using System;
using System.Collections.Generic;
using System.Text;

namespace Game.core.Stats
{
    public class StatCollection
    {
        private readonly Dictionary<StatType, Stat> _stats = new();

        // Optional: if present, BaseValue for that stat is maintained by this function
        private readonly Dictionary<StatType, Func<StatCollection, float>> _derivedBaseProviders = new();

        // Prevent circular derivations (e.g., A depends on B depends on A)
        private readonly HashSet<StatType> _derivationGuard = new();

        public void AddStat(StatType type, float baseValue)
        {
            _stats[type] = new Stat(baseValue);
        }

        public Stat GetStat(StatType type)
        {
            return _stats[type];
        }

        /// <summary>
        /// Registers a derived-base provider for a stat. When GetValue(type) is called,
        /// BaseValue will be recomputed from the provider, then modifiers will apply.
        /// </summary>
        public void RegisterDerivedBase(StatType type, Func<StatCollection, float> provider)
        {
            if (provider == null) throw new ArgumentNullException(nameof(provider));
            _derivedBaseProviders[type] = provider;
        }

        public void UnregisterDerivedBase(StatType type)
        {
            _derivedBaseProviders.Remove(type);
        }

        public bool IsDerived(StatType type) => _derivedBaseProviders.ContainsKey(type);

        public float GetValue(StatType type)
        {
            if (!_stats.TryGetValue(type, out var stat))
                throw new KeyNotFoundException($"Stat '{type}' not found in StatCollection.");

            if (_derivedBaseProviders.TryGetValue(type, out var provider))
            {
                if (!_derivationGuard.Add(type))
                    throw new InvalidOperationException($"Circular derived stat detected at '{type}'.");

                try
                {
                    float derivedBase = provider(this);
                    stat.SetBase(derivedBase);
                }
                finally
                {
                    _derivationGuard.Remove(type);
                }
            }

            return stat.GetFinalValue();
        }
    }
}
