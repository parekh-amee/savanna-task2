using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Services;

public class SimulationService : ISimulationService
{
    private readonly IMovementService _movementService;

    private readonly IReadOnlyDictionary<string , IAnimalBehavior>
        _behaviors;

    public SimulationService(IMovementService movementService , IEnumerable<IAnimalBehavior> behaviors)
    {
        ArgumentNullException.ThrowIfNull(movementService);
        ArgumentNullException.ThrowIfNull(behaviors);

        _movementService = movementService;

        _behaviors = behaviors.ToDictionary(behavior => behavior.AnimalId , StringComparer.OrdinalIgnoreCase);
    }

    public void RunRound(SavannaState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        var maximumSpeed = state.Animals.Count == 0 ? 0 : state.Animals.Max(animal => animal.Speed);

        for (var opportunity = 0; opportunity < maximumSpeed; opportunity++)
        {
            var animalsForThisOpportunity = state.Animals.Where(animal => animal.Speed > opportunity).ToArray();

            var proposedMoves = new Dictionary<Animal , Position>();

            var activeBehaviors = new Dictionary<Animal , IAnimalBehavior>();

            foreach (var animal in animalsForThisOpportunity)
            {
                if (!_behaviors.TryGetValue(animal.AnimalId , out var behavior))
                {
                    throw new InvalidOperationException($"No behaviour is registered for animal '{animal.AnimalId}'.");
                }

                proposedMoves.Add(animal , behavior.GetNextPosition(animal , state));

                activeBehaviors.Add(animal , behavior);
            }

            _movementService.ApplyMoves(proposedMoves , state);

            foreach (var (animal , behavior) in activeBehaviors)
            {
                if (state.AnimalsByPosition.TryGetValue(animal.Position , out var currentAnimal) && ReferenceEquals(currentAnimal , animal))
                {
                    behavior.PerformAction(animal , state);
                }
            }
        }
    }
}