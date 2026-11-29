using Savanna.Core.Models;
using Savanna.Core.Services;

namespace Savanna.Tests;

[TestFixture]
public class MovementServiceTests
{
    private readonly MovementService _service = new();

    [Test]
    public void ApplyMoves_ValidDestination_UpdatesAnimalAndDictionaryKey()
    {
        var state = new SavannaState { Width = 5 , Height = 5 };
        var animal = new Animal { AnimalId = "Antelope" , Position = new Position(1 , 1) };
        state.AnimalsByPosition.Add(animal.Position , animal);
        var destination = new Position(2 , 2);

        _service.ApplyMoves(new Dictionary<Animal , Position> { [animal] = destination } , state);

        Assert.That(animal.Position , Is.EqualTo(destination));
        Assert.That(state.AnimalsByPosition.ContainsKey(new Position(1 , 1)) , Is.False);
        Assert.That(state.AnimalsByPosition[destination] , Is.SameAs(animal));
    }

    [Test]
    public void ApplyMoves_AnimalStaysInSamePosition_LeavesStateUnchanged()
    {
        var state = new SavannaState { Width = 3 , Height = 3 };
        var animal = new Animal { AnimalId = "Lion" , Position = new Position(1 , 1) };
        state.AnimalsByPosition.Add(animal.Position , animal);

        _service.ApplyMoves(new Dictionary<Animal , Position> { [animal] = animal.Position } , state);

        Assert.That(state.AnimalsByPosition.Count , Is.EqualTo(1));
        Assert.That(state.AnimalsByPosition[animal.Position] , Is.SameAs(animal));
    }

    [Test]
    public void ApplyMoves_DestinationOutsideField_ThrowsArgumentOutOfRangeException()
    {
        var state = new SavannaState { Width = 3 , Height = 3 };
        var animal = new Animal { AnimalId = "Lion" , Position = new Position(1 , 1) };
        state.AnimalsByPosition.Add(animal.Position , animal);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _service.ApplyMoves(new Dictionary<Animal , Position> { [animal] = new Position(3 , 1) } , state));
    }

    [Test]
    public void ApplyMoves_DestinationOccupiedByAnotherAnimal_ThrowsInvalidOperationException()
    {
        var state = new SavannaState { Width = 3 , Height = 3 };
        var lion = new Animal { AnimalId = "Lion" , Position = new Position(0 , 0) };
        var antelope = new Animal { AnimalId = "Antelope" , Position = new Position(1 , 1) };
        state.AnimalsByPosition.Add(lion.Position , lion);
        state.AnimalsByPosition.Add(antelope.Position , antelope);

        Assert.Throws<InvalidOperationException>(() =>
            _service.ApplyMoves(new Dictionary<Animal , Position> { [lion] = antelope.Position } , state));
    }

    [Test]
    public void ApplyMoves_AnimalNotInState_ThrowsInvalidOperationException()
    {
        var state = new SavannaState { Width = 3 , Height = 3 };
        var animal = new Animal { AnimalId = "Lion" , Position = new Position(1 , 1) };

        Assert.Throws<InvalidOperationException>(() =>
            _service.ApplyMoves(new Dictionary<Animal , Position> { [animal] = new Position(1 , 2) } , state));
    }

    [Test]
    public void ApplyMoves_TwoAnimalsChooseSameEmptyDestination_BothRemainInPlace()
    {
        var state = new SavannaState { Width = 4 , Height = 4 };
        var first = new Animal { AnimalId = "Lion" , Position = new Position(0 , 0) };
        var second = new Animal { AnimalId = "Antelope" , Position = new Position(3 , 3) };
        state.AnimalsByPosition.Add(first.Position , first);
        state.AnimalsByPosition.Add(second.Position , second);
        var sharedDestination = new Position(1 , 1);

        _service.ApplyMoves(new Dictionary<Animal , Position>
        {
            [first] = sharedDestination ,
            [second] = sharedDestination
        } , state);

        Assert.That(first.Position , Is.EqualTo(new Position(0 , 0)));
        Assert.That(second.Position , Is.EqualTo(new Position(3 , 3)));
        Assert.That(state.AnimalsByPosition.ContainsKey(sharedDestination) , Is.False);
    }

    [Test]
    public void ApplyMoves_NullArguments_ThrowsArgumentNullException()
    {
        var state = new SavannaState { Width = 2 , Height = 2 };
        Assert.Throws<ArgumentNullException>(() => _service.ApplyMoves(null! , state));
        Assert.Throws<ArgumentNullException>(() => _service.ApplyMoves(new Dictionary<Animal , Position>() , null!));
    }
}
