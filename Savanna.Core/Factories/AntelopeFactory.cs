using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Factories;

public class AntelopeFactory : IAnimalFactory
{
    public string AnimalId => "Antelope";

    public Animal Create(Position position)
    {
        return new Antelope(position);
    }
}