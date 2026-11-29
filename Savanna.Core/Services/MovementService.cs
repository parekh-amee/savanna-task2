using Savanna.Core.Interfaces;
using Savanna.Core.Models;

namespace Savanna.Core.Services;

public class MovementService : IMovementService
{
    public void ApplyMoves(IReadOnlyDictionary<Animal , Position> proposedMoves , SavannaState state)
    {
        ArgumentNullException.ThrowIfNull(proposedMoves);
        ArgumentNullException.ThrowIfNull(state);

        foreach (var (animal , destination) in proposedMoves)
        {
            ArgumentNullException.ThrowIfNull(animal);

            if (!state.AnimalsByPosition.TryGetValue(animal.Position , out var currentAnimal) || !ReferenceEquals(currentAnimal , animal))
            {
                throw new InvalidOperationException("The animal does not belong to this savanna.");
            }

            if (destination.X < 0 || destination.X >= state.Width || destination.Y < 0 || destination.Y >= state.Height)
            {
                throw new ArgumentOutOfRangeException(nameof(proposedMoves) , "A destination is outside the savanna.");
            }

            if (state.AnimalsByPosition.TryGetValue(destination , out var occupant) && !ReferenceEquals(occupant , animal))
            {
                throw new InvalidOperationException("A proposed destination is already occupied.");
            }
        }

        var uniqueMoves = proposedMoves.Where(move => move.Key.Position != move.Value).GroupBy(move => move.Value).Where(group => group.Count() == 1).Select(group => group.Single()).ToArray();

        foreach (var move in uniqueMoves)
        {
            state.AnimalsByPosition.Remove(move.Key.Position);
        }

        foreach (var move in uniqueMoves)
        {
            move.Key.Position = move.Value;
            state.AnimalsByPosition.Add(move.Value , move.Key);
        }
    }
}
