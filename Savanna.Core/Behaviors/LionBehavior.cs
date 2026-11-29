using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Behaviors;

public class LionBehavior : IAnimalBehavior
{
    private static readonly string[] Prey = ["Antelope"];

    public string AnimalId => "Lion";

    public string DisplayName => "Lion";

    public char Symbol => 'L';

    public int VisionRange => 4;

    public int Speed => 2;

    public IReadOnlyCollection<string> Hunts => Prey;

    public Position GetNextPosition(Animal animal , SavannaState state)
    {
        var availablePositions = BehaviorHelper.GetAvailableNeighbours(animal , state);

        if (availablePositions.Length == 0)
        {
            return animal.Position;
        }

        var visiblePrey = BehaviorHelper.FindAnimals(state , animal.HuntsAnimalIds).Where(prey => BehaviorHelper.Distance(animal.Position , prey.Position) <= animal.VisionRange).ToArray();

        if (visiblePrey.Length == 0)
        {
            return BehaviorHelper.ChooseRandom(availablePositions);
        }

        var nearestPrey = visiblePrey.MinBy(prey => BehaviorHelper.Distance(animal.Position , prey.Position))!;

        if (BehaviorHelper.Distance(animal.Position , nearestPrey.Position) <= 1)
        {
            return animal.Position;
        }

        var shortestDistance = availablePositions.Min(position => BehaviorHelper.Distance(position , nearestPrey.Position));

        var bestPositions = availablePositions.Where(position => BehaviorHelper.Distance(position , nearestPrey.Position) == shortestDistance).ToArray();

        return BehaviorHelper.ChooseRandom(bestPositions);
    }

    public void PerformAction(Animal animal , SavannaState state)
    {
        var prey = BehaviorHelper.FindAnimals(state , animal.HuntsAnimalIds).Where(other => BehaviorHelper.Distance(animal.Position , other.Position) <= 1).MinBy(other => BehaviorHelper.Distance(animal.Position , other.Position));

        if (prey is not null)
        {
            state.AnimalsByPosition.Remove(prey.Position);
        }
    }
}