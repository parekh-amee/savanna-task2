using Moq;
using Savanna.Core.Interfaces;
using Savanna.Core.Models;
using Savanna.Core.Services;

namespace Savanna.Tests;

[TestFixture]
public class SimulationServiceTests
{
    [Test]
    public void RunRound_AnimalSpeedIsTwo_RequestsTwoMovesAndActions()
    {
        var movement = new Mock<IMovementService>();
        var behavior = new Mock<IAnimalBehavior>();

        behavior.Setup(x => x.CanHandle(It.IsAny<Animal>())).Returns(true);

        behavior.Setup(x => x.GetNextPosition(It.IsAny<Animal>() , It.IsAny<SavannaState>())).Returns((Animal animal , SavannaState _) => animal.Position);

        var service = new SimulationService(movement.Object , [behavior.Object]);

        var state = new SavannaState { Width = 4 , Height = 4 };
        var animal = new Antelope(new Position(1 , 1));

        state.AnimalsByPosition.Add(animal.Position , animal);

        service.RunRound(state);

        behavior.Verify(x => x.GetNextPosition(animal , state) , Times.Exactly(2));

        behavior.Verify(x => x.PerformAction(animal , state) , Times.Exactly(2));

        movement.Verify(x => x.ApplyMoves(It.IsAny<IReadOnlyDictionary<Animal , Position>>() , state) , Times.Exactly(2));
    }

    [Test]
    public void RunRound_AnimalSpeedIsOne_RequestsOneMoveAndAction()
    {
        var movement = new Mock<IMovementService>();
        var behavior = new Mock<IAnimalBehavior>();

        behavior.Setup(x => x.CanHandle(It.IsAny<Animal>())).Returns(true);

        behavior.Setup(x => x.GetNextPosition(It.IsAny<Animal>() , It.IsAny<SavannaState>())).Returns((Animal animal , SavannaState _) => animal.Position);

        var service = new SimulationService(movement.Object , [behavior.Object]);

        var state = new SavannaState { Width = 4 , Height = 4 };
        var animal = new SlowTestAnimal(new Position(1 , 1));

        state.AnimalsByPosition.Add(animal.Position , animal);

        service.RunRound(state);

        behavior.Verify(x => x.GetNextPosition(animal , state) , Times.Once);

        behavior.Verify(x => x.PerformAction(animal , state) , Times.Once);

        movement.Verify(x => x.ApplyMoves(It.IsAny<IReadOnlyDictionary<Animal , Position>>() , state) , Times.Once);
    }

    [Test]
    public void RunRound_UnregisteredAnimal_ThrowsInvalidOperationException()
    {
        var movement = new Mock<IMovementService>();
        var behavior = new Mock<IAnimalBehavior>();

        behavior.Setup(x => x.CanHandle(It.IsAny<Animal>())).Returns(false);

        var service = new SimulationService(movement.Object , [behavior.Object]);

        var state = new SavannaState { Width = 3 , Height = 3 };
        var animal = new UnknownTestAnimal(new Position(1 , 1));

        state.AnimalsByPosition.Add(animal.Position , animal);

        Assert.Throws<InvalidOperationException>(() => service.RunRound(state));

        movement.Verify(x => x.ApplyMoves(It.IsAny<IReadOnlyDictionary<Animal , Position>>() , It.IsAny<SavannaState>()) , Times.Never);
    }

    [Test]
    public void RunRound_EmptyState_DoesNotRequestMovement()
    {
        var movement = new Mock<IMovementService>();
        var behavior = new Mock<IAnimalBehavior>();

        var service = new SimulationService(movement.Object , [behavior.Object]);

        var state = new SavannaState { Width = 3 , Height = 3 };

        service.RunRound(state);

        movement.Verify(x => x.ApplyMoves(It.IsAny<IReadOnlyDictionary<Animal , Position>>() , state) , Times.Never);
    }

    [Test]
    public void Constructor_NullDependencies_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new SimulationService(null! , []));

        Assert.Throws<ArgumentNullException>(() => new SimulationService(new Mock<IMovementService>().Object , null!));
    }

    private sealed class SlowTestAnimal(Position position) : Animal(position , visionRange: 1 , speed: 1)
    {
        public override string AnimalId => "SlowTestAnimal";
        public override string DisplayName => "Slow Test Animal";
        public override char Symbol => 'S';
        public override IReadOnlyCollection<string> HuntsAnimalIds => [];
    }

    private sealed class UnknownTestAnimal(Position position)
        : Animal(position , visionRange: 1 , speed: 1)
    {
        public override string AnimalId => "Unknown";
        public override string DisplayName => "Unknown";
        public override char Symbol => '?';
        public override IReadOnlyCollection<string> HuntsAnimalIds => [];
    }
}