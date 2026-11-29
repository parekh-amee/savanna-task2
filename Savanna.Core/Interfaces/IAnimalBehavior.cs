using Savanna.Core.Enums;
using Savanna.Core.Models;

namespace Savanna.Core.Interfaces;

public interface IAnimalBehavior
{
    string AnimalId { get; }

    string DisplayName { get; }

    char Symbol { get; }
    

    int VisionRange { get; }

    int Speed { get; }

    IReadOnlyCollection<string> Hunts { get; }

    Position GetNextPosition(Animal animal , SavannaState state);

    void PerformAction(Animal animal , SavannaState state);
}