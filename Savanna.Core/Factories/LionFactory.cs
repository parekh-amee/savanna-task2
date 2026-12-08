using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Factories;

public class LionFactory : IAnimalFactory
{
    public string AnimalId => "Lion";

    public Animal Create(Position position)
    {
        return new Lion(position);
    }
}