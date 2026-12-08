using Savanna.Core.Factories;
using Savanna.Core.Models;
using Savanna.Core.Services;

namespace Savanna.Tests;

[TestFixture]
public class AnimalSpawnServiceTests
{
    private static AnimalSpawnService CreateService()
    {
        return new AnimalSpawnService(
        [
            new AntelopeFactory(),
            new LionFactory()
        ]);
    }

    [TestCase("Antelope" , typeof(Antelope))]
    [TestCase("antelope" , typeof(Antelope))]
    [TestCase("Lion" , typeof(Lion))]
    [TestCase("lion" , typeof(Lion))]
    public void Spawn_KnownAnimal_CreatesCorrectAnimalType(string animalId , Type expectedType)
    {
        var service = CreateService();
        var state = new SavannaState { Width = 4 , Height = 4 };

        var animal = service.Spawn(animalId , state);

        Assert.That(animal.GetType() , Is.EqualTo(expectedType));
        Assert.That(state.AnimalsByPosition[animal.Position] , Is.SameAs(animal));
        Assert.That(animal.Position.X , Is.InRange(0 , 3));
        Assert.That(animal.Position.Y , Is.InRange(0 , 3));
    }

    [Test]
    public void Spawn_Antelope_HasCorrectProperties()
    {
        var service = CreateService();
        var state = new SavannaState { Width = 4 , Height = 4 };

        var animal = service.Spawn("Antelope" , state);

        Assert.That(animal.AnimalId , Is.EqualTo("Antelope"));
        Assert.That(animal.DisplayName , Is.EqualTo("Antelope"));
        Assert.That(animal.Symbol , Is.EqualTo('A'));
        Assert.That(animal.VisionRange , Is.EqualTo(3));
        Assert.That(animal.Speed , Is.EqualTo(2));
        Assert.That(animal.HuntsAnimalIds , Is.Empty);
    }

    [Test]
    public void Spawn_Lion_HasCorrectProperties()
    {
        var service = CreateService();
        var state = new SavannaState { Width = 4 , Height = 4 };

        var animal = service.Spawn("Lion" , state);

        Assert.That(animal.AnimalId , Is.EqualTo("Lion"));
        Assert.That(animal.DisplayName , Is.EqualTo("Lion"));
        Assert.That(animal.Symbol , Is.EqualTo('L'));
        Assert.That(animal.VisionRange , Is.EqualTo(4));
        Assert.That(animal.Speed , Is.EqualTo(2));
        Assert.That(animal.HuntsAnimalIds , Does.Contain("Antelope"));
    }

    [Test]
    public void Spawn_UnknownAnimal_ThrowsArgumentException()
    {
        var service = CreateService();
        var state = new SavannaState { Width = 3 , Height = 3 };

        Assert.Throws<ArgumentException>(() => service.Spawn("Zebra" , state));
    }

    [Test]
    public void Spawn_FullField_ThrowsInvalidOperationException()
    {
        var service = CreateService();
        var state = new SavannaState { Width = 1 , Height = 1 };

        var existingAnimal = new Lion(new Position(0 , 0));

        state.AnimalsByPosition.Add(existingAnimal.Position , existingAnimal);

        Assert.Throws<InvalidOperationException>(() => service.Spawn("Antelope" , state));
    }

    [Test]
    public void Spawn_NullState_ThrowsArgumentNullException()
    {
        var service = CreateService();

        Assert.Throws<ArgumentNullException>(() => service.Spawn("Antelope" , null!));
    }

    [Test]
    public void Constructor_DuplicateFactoryIds_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new AnimalSpawnService(
            [
                new AntelopeFactory(),
                new AntelopeFactory()
            ]));
    }
}
