namespace Savanna.Core.Models;

public class SavannaState
{
    public int Width { get; init; }

    public int Height { get; init; }

    public Dictionary<Position , Animal> AnimalsByPosition { get; } = new();

    public IReadOnlyCollection<Animal> Animals => AnimalsByPosition.Values;
}