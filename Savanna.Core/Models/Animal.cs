using Savanna.Core.Enums;

namespace Savanna.Core.Models;

public class Animal
{
    public string AnimalId { get; set; } = string.Empty;

    public Position Position { get; set; }

    public int VisionRange { get; set; }

    public int Speed { get; set; }

    public IReadOnlyCollection<string> HuntsAnimalIds { get; set; } = Array.Empty<string>();
}