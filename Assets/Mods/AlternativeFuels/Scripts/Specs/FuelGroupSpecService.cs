using System.Collections.Frozen;
using System.Collections.Generic;
using Timberborn.BlueprintSystem;
using Timberborn.SingletonSystem;

namespace AlternativeFuels
{
    public class FuelGroupSpecService : ILoadableSingleton
    {
        public readonly ISpecService _specService;

        public FrozenDictionary<string, FuelGroupSpec> _fuelGroupSpecs;

        public static FuelGroupSpecService instance;

        public FuelGroupSpecService(ISpecService specService)
        {
            _specService = specService;
        }

        public void Load()
        {
            _fuelGroupSpecs = _specService.GetSpecs<FuelGroupSpec>()
                .ToFrozenDictionary((FuelGroupSpec spec) => spec.BaseFuel, (FuelGroupSpec
                spec) => spec);
            instance = this;
        }

        public FuelGroupSpec GetFuelGroup(string baseFuelID)
        {
            if (_fuelGroupSpecs.ContainsKey(baseFuelID))
            {
                return _fuelGroupSpecs[baseFuelID];
            } else
            {
                return null;
            }
        }

        public IEnumerable<FuelGroupSpec> GetFuelGroups()
        {
            return _fuelGroupSpecs.Values;
        }
    }
}
