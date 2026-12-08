using Savanna.Core.Models;

namespace Savanna.Core.Behaviors;

public class LionBehavior : AnimalBehavior<Lion>
{
    protected override IEnumerable<Animal> FindTargets(Lion animal , SavannaState state)
    {
        return FindAnimals(state , animal.HuntsAnimalIds);
    }

    protected override Position SelectPosition(Lion animal , IReadOnlyCollection<Position> availablePositions , IReadOnlyCollection<Animal> visibleTargets)
    {
        var nearestPrey = visibleTargets.MinBy(prey => Distance(animal.Position , prey.Position))!;

        if (Distance(animal.Position , nearestPrey.Position) <= 1)
            return animal.Position;

        var shortestDistance = availablePositions.Min(position => Distance(position , nearestPrey.Position));
        var bestPositions = availablePositions.Where(position => Distance(position , nearestPrey.Position) == shortestDistance).ToArray();

        return ChooseRandom(bestPositions);
    }

    protected override void PerformAnimalAction(Lion animal , SavannaState state)
    {
        var prey = FindAnimals(state , animal.HuntsAnimalIds).Where(other => Distance(animal.Position , other.Position) <= 1).MinBy(other => Distance(animal.Position , other.Position));

        if (prey is not null)
            state.AnimalsByPosition.Remove(prey.Position);
    }
}
