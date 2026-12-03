using Savanna.Core.Models;

namespace Savanna.Core.Interfaces;

public interface IMovementService
{
    void ApplyMoves(IReadOnlyDictionary<Animal , Position> proposedMoves , SavannaState state);
}