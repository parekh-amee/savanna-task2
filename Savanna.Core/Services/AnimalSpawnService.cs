using Savanna.Core.Factories;
using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Services;

public class AnimalSpawnService : IAnimalSpawnService
{
    private readonly IReadOnlyDictionary<string , IAnimalFactory> _factories;

    public AnimalSpawnService(IEnumerable<IAnimalFactory> factories)
    {
        ArgumentNullException.ThrowIfNull(factories);

        var registeredFactories = new Dictionary<string , IAnimalFactory>(StringComparer.OrdinalIgnoreCase);

        foreach (var factory in factories)
        {
            ArgumentNullException.ThrowIfNull(factory);

            if (string.IsNullOrWhiteSpace(factory.AnimalId))
                throw new ArgumentException("A factory must provide an animal ID." , nameof(factories));

            if (!registeredFactories.TryAdd(factory.AnimalId.Trim() , factory))
            {
                throw new ArgumentException($"A factory for '{factory.AnimalId}' is already registered." , nameof(factories));
            }
        }

        _factories = registeredFactories;
    }

    public Animal Spawn(string animalId , SavannaState state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(animalId);
        ArgumentNullException.ThrowIfNull(state);

        if (!_factories.TryGetValue(animalId.Trim() , out var factory))
            throw new ArgumentException($"Unknown animal type: '{animalId}'." , nameof(animalId));

        var availablePositions = new List<Position>();

        for (var x = 0; x < state.Width; x++)
        {
            for (var y = 0; y < state.Height; y++)
            {
                var position = new Position(x , y);

                if (!state.AnimalsByPosition.ContainsKey(position)) availablePositions.Add(position);
            }
        }

        if (availablePositions.Count == 0)
            throw new InvalidOperationException("There are no available positions in the savanna.");

        var positionToUse = availablePositions[Random.Shared.Next(availablePositions.Count)];
        var animal = factory.Create(positionToUse);

        state.AnimalsByPosition.Add(positionToUse , animal);

        return animal;
    }
}
