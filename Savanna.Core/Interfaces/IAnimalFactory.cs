using Savanna.Core.Models;

namespace Savanna.Core.Interfaces;

public interface IAnimalFactory
{
    string AnimalId { get; }

    Animal Create(Position position);
}
