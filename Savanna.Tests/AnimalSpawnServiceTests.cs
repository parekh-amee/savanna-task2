using Moq;
using Savanna.Core.Interfaces;
using Savanna.Core.Models;
using Savanna.Core.Services;

namespace Savanna.Tests;

[TestFixture]
public class AnimalSpawnServiceTests
{
    private static Mock<IAnimalBehavior> CreateBehavior(
        string id = "Antelope" , int visionRange = 3 , int speed = 2 ,
        params string[] hunts)
    {
        var behavior = new Mock<IAnimalBehavior>();
        behavior.SetupGet(x => x.AnimalId).Returns(id);
        behavior.SetupGet(x => x.VisionRange).Returns(visionRange);
        behavior.SetupGet(x => x.Speed).Returns(speed);
        behavior.SetupGet(x => x.Hunts).Returns(hunts);
        return behavior;
    }

    [Test]
    public void Spawn_RegisteredAnimal_AddsAnimalWithBehaviorProperties()
    {
        var behavior = CreateBehavior("Antelope" , 3 , 2);
        var service = new AnimalSpawnService([behavior.Object]);
        var state = new SavannaState { Width = 4 , Height = 4 };

        var animal = service.Spawn("antelope" , state);

        Assert.That(animal.AnimalId , Is.EqualTo("Antelope"));
        Assert.That(animal.VisionRange , Is.EqualTo(3));
        Assert.That(animal.Speed , Is.EqualTo(2));
        Assert.That(state.AnimalsByPosition[animal.Position] , Is.SameAs(animal));
        Assert.That(animal.Position.X , Is.InRange(0 , 3));
        Assert.That(animal.Position.Y , Is.InRange(0 , 3));
    }

    [Test]
    public void Spawn_UnknownAnimal_ThrowsArgumentException()
    {
        var service = new AnimalSpawnService([CreateBehavior().Object]);
        var state = new SavannaState { Width = 3 , Height = 3 };

        Assert.Throws<ArgumentException>(() => service.Spawn("Zebra" , state));
    }

    [Test]
    public void Spawn_FullField_ThrowsInvalidOperationException()
    {
        var service = new AnimalSpawnService([CreateBehavior().Object]);
        var state = new SavannaState { Width = 1 , Height = 1 };
        var existing = new Animal { AnimalId = "Lion" , Position = new Position(0 , 0) };
        state.AnimalsByPosition.Add(existing.Position , existing);

        Assert.Throws<InvalidOperationException>(() => service.Spawn("Antelope" , state));
    }

    [Test]
    public void Spawn_NullState_ThrowsArgumentNullException()
    {
        var service = new AnimalSpawnService([CreateBehavior().Object]);

        Assert.Throws<ArgumentNullException>(() => service.Spawn("Antelope" , null!));
    }

    [Test]
    public void Constructor_NullBehaviors_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new AnimalSpawnService(null!));
    }
}