using Savanna.ConsoleApp.Configuration;
using Savanna.ConsoleApp.Views;
using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.ConsoleApp.Controllers;

public class SavannaController
{
    private readonly SavannaState _state;
    private readonly SavannaSettings _settings;
    private readonly ConsoleView _view;

    private readonly IAnimalSpawnService _spawnService;
    private readonly ISimulationService _simulationService;

    public SavannaController(SavannaState state , SavannaSettings settings , ConsoleView view , IAnimalSpawnService spawnService , ISimulationService simulationService)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(view);
        ArgumentNullException.ThrowIfNull(spawnService);
        ArgumentNullException.ThrowIfNull(simulationService);

        _state = state;
        _settings = settings;
        _view = view;
        _spawnService = spawnService;
        _simulationService = simulationService;
    }

    public void Run()
    {
        var isRunning = true;

        while (isRunning)
        {
            _view.Render(_state , _settings);

            var key = _view.ReadKey();

            try
            {
                if (key == _settings.QuitKey)
                {
                    isRunning = false;
                }
                else if (key == _settings.RunRoundKey)
                {
                    _simulationService.RunRound(_state);
                }
                else if (_settings.SpawnKeys.TryGetValue(key , out var animalId))
                {
                    _spawnService.Spawn(animalId , _state);
                }
            }
            catch (InvalidOperationException exception)
            {
                _view.DisplayMessage(exception.Message);
                _view.DisplayMessage("Press any key to continue...");
                _view.ReadKey();
            }
        }

        _view.DisplayMessage("Savanna simulation finished.");
    }
}