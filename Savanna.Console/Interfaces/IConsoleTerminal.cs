namespace Savanna.ConsoleApp.Interfaces;

public interface IConsoleTerminal
{
    ConsoleKey ReadKey();

    void ClearScreen();
}