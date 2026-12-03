using System.Text;
using Savanna.ConsoleApp.Configuration;
using Savanna.ConsoleApp.Interfaces;
using Savanna.Core.Models;

namespace Savanna.ConsoleApp.Views;

public class ConsoleView
{
    private readonly IConsoleTerminal _terminal;
    private readonly TextWriter _output;

    public ConsoleView(IConsoleTerminal terminal , TextWriter? output = null)
    {
        ArgumentNullException.ThrowIfNull(terminal);

        _terminal = terminal;
        _output = output ?? global::System.Console.Out;
    }

    public void Render(SavannaState state , SavannaSettings settings)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(settings);

        _terminal.ClearScreen();

        var frame = new StringBuilder();

        frame.AppendLine("========== SAVANNA ==========");
        frame.AppendLine();

        for (var y = 0; y < state.Height; y++)
        {
            for (var x = 0; x < state.Width; x++)
            {
                var position = new Position(x , y);

                if (state.AnimalsByPosition.TryGetValue(position , out var animal))
                {
                    frame.Append(animal.Symbol).Append(' ');
                }
                else
                {
                    frame.Append(". ");
                }
            }

            frame.AppendLine();
        }

        frame.AppendLine();

        foreach (var spawnKey in settings.SpawnKeys)
        {
            var count = state.Animals.Count(animal => string.Equals(animal.AnimalId , spawnKey.Value , StringComparison.OrdinalIgnoreCase));

            frame.AppendLine($"{spawnKey.Value}: {count}");
        }

        frame.AppendLine();

        foreach (var spawnKey in settings.SpawnKeys)
        {
            frame.AppendLine($"{spawnKey.Key} - Add {spawnKey.Value}");
        }

        frame.AppendLine($"{settings.RunRoundKey} - Run one round");
        frame.AppendLine($"{settings.QuitKey} - Quit");

        _output.Write(frame.ToString());
    }

    public ConsoleKey ReadKey() => _terminal.ReadKey();

    public void DisplayMessage(string message)
    {
        _output.WriteLine(message);
    }
}