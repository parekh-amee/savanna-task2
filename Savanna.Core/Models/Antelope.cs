using Savanna.Core.Models;

namespace Savanna.Core.Models;

public class Antelope : Animal
{
    private static readonly string[] NoHuntingTargets = [];

    public Antelope(Position position) : base(position , visionRange: 3 , speed: 2)
    {
    }

    public override string AnimalId => "Antelope";

    public override string DisplayName => "Antelope";

    public override char Symbol => 'A';

    public override IReadOnlyCollection<string> HuntsAnimalIds => NoHuntingTargets;
}