
using System.Collections.Immutable;
using Timberborn.BlueprintSystem;

namespace AlternativeFuels
{
    public record FuelGroupSpec : ComponentSpec
    {
        [Serialize]
        public string BaseFuel { get; init; }

        [Serialize]
        public ImmutableArray<FuelGroupFuelSpec> AlternativeFuels { get; init; }
    }

    public record FuelGroupFuelSpec
    {
        [Serialize]
        public string Fuel { get; init; }

        [Serialize]
        public float FuelCyclesMultiplier { get; init; }

        [Serialize]
        public float FuelCapacityMultiplier { get; init; }
    }
}