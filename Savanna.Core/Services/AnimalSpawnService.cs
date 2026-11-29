using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Services;

public class AnimalSpawnService : IAnimalSpawnService
{
    private readonly IReadOnlyDictionary<string , IAnimalBehavior>
        _behaviors;

    public AnimalSpawnService(IEnumerable<IAnimalBehavior> behaviors)
    {
        ArgumentNullException.ThrowIfNull(behaviors);

        _behaviors = behaviors.ToDictionary(behavior => behavior.AnimalId , StringComparer.OrdinalIgnoreCase);
    }

    public Animal Spawn(string animalId , SavannaState state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(animalId);
        ArgumentNullException.ThrowIfNull(state);

        if (!_behaviors.TryGetValue(animalId , out var behavior))
        {
            throw new ArgumentException($"No animal behaviour is registered for '{animalId}'." , nameof(animalId));
        }

        var availablePositions = new List<Position>();

        for (var x = 0; x < state.Width; x++)
        {
            for (var y = 0; y < state.Height; y++)
            {
                var position = new Position(x , y);

                if (!state.AnimalsByPosition.ContainsKey(position))
                {
                    availablePositions.Add(position);
                }
            }
        }

        if (availablePositions.Count == 0)
        {
            throw new InvalidOperationException(
                "There are no available positions in the savanna.");
        }

        var positionToUse = availablePositions[Random.Shared.Next(availablePositions.Count)];

        var animal = new Animal
        {
            AnimalId = behavior.AnimalId ,
            Position = positionToUse ,
            VisionRange = behavior.VisionRange ,
            Speed = behavior.Speed ,
            HuntsAnimalIds = behavior.Hunts.ToArray()
        };

        state.AnimalsByPosition.Add(positionToUse , animal);

        return animal;
    }
}