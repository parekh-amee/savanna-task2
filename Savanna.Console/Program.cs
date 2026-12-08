using Savanna.ConsoleApp.Configuration;
using Savanna.ConsoleApp.Controllers;
using Savanna.ConsoleApp.Services;
using Savanna.ConsoleApp.Views;
using Savanna.Core.Behaviors;
using Savanna.Core.Factories;
using Savanna.Core.Interfaces;
using Savanna.Core.Models;
using Savanna.Core.Services;

var settings = new SavannaSettings();

var state = new SavannaState
{
    Width = settings.FieldWidth ,
    Height = settings.FieldHeight
};

IAnimalBehavior[] behaviors =
[
    new AntelopeBehavior(),
    new LionBehavior()
];

IAnimalFactory[] factories =
[
    new AntelopeFactory(),
    new LionFactory()
];

IMovementService movementService = new MovementService();

IAnimalSpawnService spawnService = new AnimalSpawnService(factories);

ISimulationService simulationService = new SimulationService(movementService , behaviors);

var terminal = new ConsoleTerminal();

var view = new ConsoleView(terminal);

var controller = new SavannaController(state , settings , view , spawnService , simulationService);

controller.Run();