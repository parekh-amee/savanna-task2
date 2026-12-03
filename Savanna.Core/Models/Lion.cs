namespace Savanna.Core.Models;

public class Lion : Animal
{
    private static readonly string[] Prey = ["Antelope"];

    public Lion(Position position) : base(position , visionRange: 4 , speed: 2)
    {
    }

    public override string AnimalId => "Lion";

    public override string DisplayName => "Lion";

    public override char Symbol => 'L';

    public override IReadOnlyCollection<string> HuntsAnimalIds => Prey;
}