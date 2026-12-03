using Savanna.Core.Models;

namespace Savanna.Core.Interfaces;

public interface IAnimalSpawnService
{
    Animal Spawn(string animalId , SavannaState state);
}