using Savanna.Core.Models;

namespace Savanna.Core.Behaviors;

public class AntelopeBehavior : AnimalBehavior<Antelope>
{
    protected override IEnumerable<Animal> FindTargets(Antelope animal , SavannaState state)
    {
        return FindThreats(state , animal);
    }

    protected override Position SelectPosition(Antelope animal , IReadOnlyCollection<Position> availablePositions , IReadOnlyCollection<Animal> visibleTargets)
    {
        var safestDistance = availablePositions.Max(position => visibleTargets.Min(threat => Distance(position , threat.Position)));

        var safestPositions = availablePositions.Where(position => visibleTargets.Min(threat => Distance(position , threat.Position)) == safestDistance).ToArray();

        return ChooseRandom(safestPositions);
    }
}
