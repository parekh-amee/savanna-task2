namespace Savanna.Core.Models;

public abstract class Animal
{
    protected Animal(Position position , int visionRange , int speed)
    {
        Position = position;
        VisionRange = visionRange;
        Speed = speed;
    }

    public Position Position { get; set; }

    public int VisionRange { get; }

    public int Speed { get; }

    public abstract string AnimalId { get; }

    public virtual string DisplayName => AnimalId;

    public abstract char Symbol { get; }

    public abstract IReadOnlyCollection<string> HuntsAnimalIds { get; }
}