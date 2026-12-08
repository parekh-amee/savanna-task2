using Savanna.ConsoleApp.Interfaces;

namespace Savanna.ConsoleApp.Services;

public class ConsoleTerminal : IConsoleTerminal
{
    public ConsoleKey ReadKey()
    {
        return global::System.Console.ReadKey(intercept: true).Key;
    }

    public void ClearScreen()
    {
        global::System.Console.Clear();

        global::System.Console.SetCursorPosition(0 , 0);
    }
}