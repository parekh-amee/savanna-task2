using Moq;
using Savanna.ConsoleApp.Configuration;
using Savanna.ConsoleApp.Controllers;
using Savanna.ConsoleApp.Views;
using Savanna.Core.Factories;
using Savanna.Core.Interfaces;
using Savanna.Core.Models;
using Savanna.Core.Services;

namespace Savanna.Tests;

[TestFixture]
public class SavannaControllerTests
{
    private static AnimalSpawnService CreateSpawnService()
    {
        return new AnimalSpawnService(
        [
            new AntelopeFactory(),
            new LionFactory()
        ]);
    }

    [Test]
    public void Run_WhenUserPressesA_AddsAntelope()
    {
        var terminal = new FakeConsoleTerminal(ConsoleKey.A , ConsoleKey.Q);

        var output = new StringWriter();
        var state = new SavannaState { Width = 5 , Height = 5 };
        var settings = new SavannaSettings();
        var view = new ConsoleView(terminal , output);
        var spawn = CreateSpawnService();
        var simulation = new Mock<ISimulationService>();

        var controller = new SavannaController(state , settings , view , spawn , simulation.Object);

        controller.Run();

        Assert.That(state.Animals , Has.Count.EqualTo(1));
        Assert.That(state.Animals.Single() , Is.TypeOf<Antelope>());
        Assert.That(state.Animals.Single().AnimalId , Is.EqualTo("Antelope"));
        Assert.That(output.ToString() , Does.Contain("Savanna simulation finished."));
    }

    [Test]
    public void Run_WhenUserPressesRoundKey_RunsSimulation()
    {
        var terminal = new FakeConsoleTerminal(ConsoleKey.Enter , ConsoleKey.Q);

        var output = new StringWriter();
        var state = new SavannaState { Width = 5 , Height = 5 };
        var simulation = new Mock<ISimulationService>();

        var controller = new SavannaController(state , new SavannaSettings() , new ConsoleView(terminal , output) , CreateSpawnService() , simulation.Object);

        controller.Run();

        simulation.Verify(x => x.RunRound(state) , Times.Once);
    }

    [Test]
    public void Run_WhenUserPressesL_AddsLion()
    {
        var terminal = new FakeConsoleTerminal(ConsoleKey.L , ConsoleKey.Q);

        var state = new SavannaState { Width = 5 , Height = 5 };
        var output = new StringWriter();

        var controller = new SavannaController(state , new SavannaSettings() , new ConsoleView(terminal , output) , CreateSpawnService() ,
            new Mock<ISimulationService>().Object);

        controller.Run();

        Assert.That(state.Animals , Has.Count.EqualTo(1));
        Assert.That(state.Animals.Single() , Is.TypeOf<Lion>());
    }

    [Test]
    public void Constructor_NullDependencies_ThrowsArgumentNullException()
    {
        var state = new SavannaState { Width = 2 , Height = 2 };
        var settings = new SavannaSettings();
        var terminal = new FakeConsoleTerminal(ConsoleKey.Q);
        var view = new ConsoleView(terminal , new StringWriter());
        var spawn = CreateSpawnService();
        var simulation = new Mock<ISimulationService>();

        Assert.Throws<ArgumentNullException>(() => new SavannaController(null! , settings , view , spawn , simulation.Object));
        Assert.Throws<ArgumentNullException>(() => new SavannaController(state , null! , view , spawn , simulation.Object));
        Assert.Throws<ArgumentNullException>(() => new SavannaController(state , settings , null! , spawn , simulation.Object));
        Assert.Throws<ArgumentNullException>(() => new SavannaController(state , settings , view , null! , simulation.Object));
        Assert.Throws<ArgumentNullException>(() => new SavannaController(state , settings , view , spawn , null!));
    }
}