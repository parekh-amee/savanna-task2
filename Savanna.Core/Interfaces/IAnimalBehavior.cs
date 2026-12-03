using Savanna.Core.Models;

namespace Savanna.Core.Interfaces;

public interface IAnimalBehavior
{
    bool CanHandle(Animal animal);

    Position GetNextPosition(Animal animal , SavannaState state);

    void PerformAction(Animal animal , SavannaState state);
}