namespace Savanna.ConsoleApp.Configuration;

public class SavannaSettings
{
    public int FieldWidth { get; init; } = 10;

    public int FieldHeight { get; init; } = 10;

    public ConsoleKey QuitKey { get; init; } = ConsoleKey.Q;

    public ConsoleKey RunRoundKey { get; init; } = ConsoleKey.Enter;

    public IReadOnlyDictionary<ConsoleKey , string> SpawnKeys { get; init; } = new Dictionary<ConsoleKey , string>
    {
        [ConsoleKey.A] = "Antelope" ,
        [ConsoleKey.L] = "Lion"
    };
}