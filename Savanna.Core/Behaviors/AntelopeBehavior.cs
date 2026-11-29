using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Behaviors;

public class AntelopeBehavior : IAnimalBehavior
{
    private static readonly string[] NoHuntingTargets = [];

    public string AnimalId => "Antelope";

    public string DisplayName => "Antelope";

    public char Symbol => 'A';

    public int VisionRange => 3;

    public int Speed => 2;

    public IReadOnlyCollection<string> Hunts => NoHuntingTargets;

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
        // Antelopes have no special action in Iteration 1.
    }
}