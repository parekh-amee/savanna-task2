using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Behaviors;

public abstract class AnimalBehavior<TAnimal> : IAnimalBehavior
    where TAnimal : Animal
{
    public bool CanHandle(Animal animal)
    {
        ArgumentNullException.ThrowIfNull(animal);
        return animal is TAnimal;
    }

    public Position GetNextPosition(Animal animal , SavannaState state)
    {
        ArgumentNullException.ThrowIfNull(animal);
        ArgumentNullException.ThrowIfNull(state);

        var typedAnimal = GetTypedAnimal(animal);
        var availablePositions = GetAvailableNeighbours(typedAnimal , state);

        if (availablePositions.Length == 0)
            return typedAnimal.Position;

        var visibleTargets = FindTargets(typedAnimal , state).Where(target => Distance(typedAnimal.Position , target.Position) <= typedAnimal.VisionRange).ToArray();

        if (visibleTargets.Length == 0)
            return ChooseRandom(availablePositions);

        return SelectPosition(typedAnimal , availablePositions , visibleTargets);
    }

    public void PerformAction(Animal animal , SavannaState state)
    {
        ArgumentNullException.ThrowIfNull(animal);
        ArgumentNullException.ThrowIfNull(state);

        PerformAnimalAction(GetTypedAnimal(animal) , state);
    }

    protected abstract IEnumerable<Animal> FindTargets(TAnimal animal , SavannaState state);

    protected abstract Position SelectPosition(TAnimal animal , IReadOnlyCollection<Position> availablePositions , IReadOnlyCollection<Animal> visibleTargets);

    protected virtual void PerformAnimalAction(TAnimal animal , SavannaState state)
    {
    }

    protected static int Distance(Position first , Position second)
    {
        return Math.Max(Math.Abs(first.X - second.X) , Math.Abs(first.Y - second.Y));
    }

    protected static Position[] GetAvailableNeighbours(Animal animal , SavannaState state)
    {
        var positions = new List<Position>();

        for (var x = -1; x <= 1; x++)
        {
            for (var y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                    continue;

                var position = new Position(animal.Position.X + x , animal.Position.Y + y);

                if (position.X < 0 || position.X >= state.Width || position.Y < 0 || position.Y >= state.Height)
                    continue;

                if (state.AnimalsByPosition.TryGetValue(position , out var occupant) && !ReferenceEquals(occupant , animal))
                    continue;

                positions.Add(position);
            }
        }

        return positions.ToArray();
    }

    protected static Position ChooseRandom(IReadOnlyList<Position> positions)
    {
        if (positions.Count == 0)
            throw new ArgumentException("The positions collection cannot be empty." , nameof(positions));

        return positions[Random.Shared.Next(positions.Count)];
    }

    protected static Animal[] FindAnimals(SavannaState state , IReadOnlyCollection<string> animalIds)
    {
        return state.Animals.Where(animal => animalIds.Contains(animal.AnimalId , StringComparer.OrdinalIgnoreCase)).ToArray();
    }

    protected static Animal[] FindThreats(SavannaState state , Animal animal)
    {
        return state.Animals.Where(other => !ReferenceEquals(other , animal) && other.HuntsAnimalIds.Contains(animal.AnimalId , StringComparer.OrdinalIgnoreCase)).ToArray();
    }

    private static TAnimal GetTypedAnimal(Animal animal)
    {
        if (animal is TAnimal typedAnimal)
            return typedAnimal;

        throw new ArgumentException($"This behaviour only supports {typeof(TAnimal).Name}." , nameof(animal));
    }
}
