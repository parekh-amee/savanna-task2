using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Behaviors;

public class AntelopeBehavior : IAnimalBehavior
{
    public bool CanHandle(Animal animal)
    {
        return animal is Antelope;
    }

    public Position GetNextPosition(Animal animal , SavannaState state)
    {
        var availablePositions = BehaviorHelper.GetAvailableNeighbours(animal , state);

        if (availablePositions.Length == 0)
        {
            return animal.Position;
        }

        var visibleThreats = BehaviorHelper.FindThreats(state , animal).Where(threat => BehaviorHelper.Distance(animal.Position , threat.Position) <= animal.VisionRange).ToArray();

        if (visibleThreats.Length == 0)
        {
            return BehaviorHelper.ChooseRandom(availablePositions);
        }

        var safestDistance = availablePositions.Max(position => visibleThreats.Min(threat => BehaviorHelper.Distance(position , threat.Position)));

        var safestPositions = availablePositions.Where(position => visibleThreats.Min(threat => BehaviorHelper.Distance(position , threat.Position)) == safestDistance).ToArray();

        return BehaviorHelper.ChooseRandom(safestPositions);
    }

    public void PerformAction(Animal animal , SavannaState state)
    {
        //no special action for antelope, they just move away from threats
    }
}