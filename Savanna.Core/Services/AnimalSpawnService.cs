using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Services;

public class AnimalSpawnService : IAnimalSpawnService
{
    public Animal Spawn(string animalId , SavannaState state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(animalId);
        ArgumentNullException.ThrowIfNull(state);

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
            throw new InvalidOperationException("There are no available positions in the savanna.");
        }

        var positionToUse = availablePositions[Random.Shared.Next(availablePositions.Count)];

        Animal animal = animalId.Trim().ToLowerInvariant() switch
        {
            "antelope" => new Antelope(positionToUse),
            "lion" => new Lion(positionToUse),
            _ => throw new ArgumentException($"Unknown animal type: '{animalId}'." , nameof(animalId))
        };

        state.AnimalsByPosition.Add(positionToUse , animal);

        return animal;
    }
}