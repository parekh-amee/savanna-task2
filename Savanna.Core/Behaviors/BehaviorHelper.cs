using Savanna.Core.Models;

namespace Savanna.Core.Behaviors;

internal static class BehaviorHelper
{
    public static int Distance(Position first , Position second)
    {
        return Math.Max(Math.Abs(first.X - second.X) , Math.Abs(first.Y - second.Y));
    }

    public static Position[] GetAvailableNeighbours(Animal animal , SavannaState state)
    {
        var positions = new List<Position>();

        for (var xOffset = -1; xOffset <= 1; xOffset++)
        {
            for (var yOffset = -1; yOffset <= 1; yOffset++)
            {
                if (xOffset == 0 && yOffset == 0)
                {
                    continue;
                }

                var candidate = new Position(animal.Position.X + xOffset , animal.Position.Y + yOffset);

                var isInsideField = candidate.X >= 0 && candidate.X < state.Width && candidate.Y >= 0 && candidate.Y < state.Height;

                var isOccupied = state.AnimalsByPosition.TryGetValue(candidate , out var occupant) && !ReferenceEquals(occupant , animal);

                if (isInsideField && !isOccupied)
                {
                    positions.Add(candidate);
                }
            }
        }

        return positions.ToArray();
    }

    public static Position ChooseRandom(IReadOnlyList<Position> positions)
    {
        return positions[Random.Shared.Next(positions.Count)];
    }

    public static Animal[] FindAnimals(SavannaState state , IReadOnlyCollection<string> animalIds)
    {
        return state.Animals.Where(animal => animalIds.Contains(animal.AnimalId , StringComparer.OrdinalIgnoreCase)).ToArray();
    }

    public static Animal[] FindThreats(SavannaState state , Animal animal)
    {
        return state.Animals.Where(other => !ReferenceEquals(other , animal) && other.HuntsAnimalIds.Contains(animal.AnimalId , StringComparer.OrdinalIgnoreCase)).ToArray();
    }
}