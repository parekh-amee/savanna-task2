using Savanna.Core.Behaviors;
using Savanna.Core.Models;

namespace Savanna.Tests;

[TestFixture]
public class AnimalBehaviorTests
{
    [Test]
    public void AntelopeBehavior_WhenLionIsVisible_ChoosesASaferNeighbour()
    {
        var state = new SavannaState { Width = 7 , Height = 7 };
        var antelope = new Animal
        {
            AnimalId = "Antelope" ,
            Position = new Position(3 , 3) ,
            VisionRange = 3 ,
            HuntsAnimalIds = Array.Empty<string>()
        };
        var lion = new Animal
        {
            AnimalId = "Lion" ,
            Position = new Position(4 , 3) ,
            HuntsAnimalIds = new[] { "Antelope" }
        };
        state.AnimalsByPosition.Add(antelope.Position , antelope);
        state.AnimalsByPosition.Add(lion.Position , lion);
        var behavior = new AntelopeBehavior();

        var next = behavior.GetNextPosition(antelope , state);

        Assert.That(next , Is.Not.EqualTo(antelope.Position));
        Assert.That(Math.Max(Math.Abs(next.X - lion.Position.X) , Math.Abs(next.Y - lion.Position.Y)) , Is.GreaterThan(1));
    }

    [Test]
    public void AntelopeBehavior_WhenNoThreatIsVisible_ChoosesAnAdjacentPosition()
    {
        var state = new SavannaState { Width = 5 , Height = 5 };
        var antelope = new Animal { AnimalId = "Antelope" , Position = new Position(2 , 2) , VisionRange = 3 };
        state.AnimalsByPosition.Add(antelope.Position , antelope);

        var next = new AntelopeBehavior().GetNextPosition(antelope , state);

        var distance = Math.Max(Math.Abs(next.X - antelope.Position.X) , Math.Abs(next.Y - antelope.Position.Y));
        Assert.That(distance , Is.EqualTo(1));
    }

    [Test]
    public void AntelopeBehavior_WhenCompletelySurrounded_StaysInPlace()
    {
        var state = new SavannaState { Width = 3 , Height = 3 };
        var antelope = new Animal { AnimalId = "Antelope" , Position = new Position(1 , 1) , VisionRange = 3 };
        state.AnimalsByPosition.Add(antelope.Position , antelope);
        for (var x = 0; x < 3; x++)
            for (var y = 0; y < 3; y++)
            {
                var position = new Position(x , y);
                if (position != antelope.Position)
                    state.AnimalsByPosition.Add(position , new Animal { AnimalId = "Blocker" , Position = position });
            }

        Assert.That(new AntelopeBehavior().GetNextPosition(antelope , state) , Is.EqualTo(antelope.Position));
    }

    [Test]
    public void LionBehavior_WhenPreyIsVisible_MovesCloserToPrey()
    {
        var state = new SavannaState { Width = 8 , Height = 5 };
        var lion = new Animal { AnimalId = "Lion" , Position = new Position(1 , 2) , VisionRange = 4 , HuntsAnimalIds = new[] { "Antelope" } };
        var antelope = new Animal { AnimalId = "Antelope" , Position = new Position(4 , 2) };
        state.AnimalsByPosition.Add(lion.Position , lion);
        state.AnimalsByPosition.Add(antelope.Position , antelope);

        var next = new LionBehavior().GetNextPosition(lion , state);

        var oldDistance = Math.Max(Math.Abs(lion.Position.X - antelope.Position.X) , Math.Abs(lion.Position.Y - antelope.Position.Y));
        var newDistance = Math.Max(Math.Abs(next.X - antelope.Position.X) , Math.Abs(next.Y - antelope.Position.Y));
        Assert.That(newDistance , Is.LessThan(oldDistance));
    }

    [Test]
    public void LionBehavior_WhenPreyIsAdjacent_StaysInPlaceSoItCanHunt()
    {
        var state = new SavannaState { Width = 5 , Height = 5 };
        var lion = new Animal { AnimalId = "Lion" , Position = new Position(2 , 2) , VisionRange = 4 , HuntsAnimalIds = new[] { "Antelope" } };
        var antelope = new Animal { AnimalId = "Antelope" , Position = new Position(3 , 2) };
        state.AnimalsByPosition.Add(lion.Position , lion);
        state.AnimalsByPosition.Add(antelope.Position , antelope);

        Assert.That(new LionBehavior().GetNextPosition(lion , state) , Is.EqualTo(lion.Position));
    }

    [Test]
    public void LionBehavior_PerformAction_WhenPreyIsAdjacent_RemovesPreyFromState()
    {
        var state = new SavannaState { Width = 5 , Height = 5 };
        var lion = new Animal { AnimalId = "Lion" , Position = new Position(2 , 2) , HuntsAnimalIds = new[] { "Antelope" } };
        var antelope = new Animal { AnimalId = "Antelope" , Position = new Position(3 , 2) };
        state.AnimalsByPosition.Add(lion.Position , lion);
        state.AnimalsByPosition.Add(antelope.Position , antelope);

        new LionBehavior().PerformAction(lion , state);

        Assert.That(state.Animals , Does.Contain(lion));
        Assert.That(state.Animals , Does.Not.Contain(antelope));
        Assert.That(state.AnimalsByPosition.ContainsKey(antelope.Position) , Is.False);
    }

    [Test]
    public void AntelopeBehavior_PerformAction_DoesNotRemoveAnimal()
    {
        var state = new SavannaState { Width = 3 , Height = 3 };
        var antelope = new Animal { AnimalId = "Antelope" , Position = new Position(1 , 1) };
        state.AnimalsByPosition.Add(antelope.Position , antelope);

        new AntelopeBehavior().PerformAction(antelope , state);

        Assert.That(state.Animals , Does.Contain(antelope));
    }
}
