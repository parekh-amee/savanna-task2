using Savanna.ConsoleApp.Configuration;
using Savanna.ConsoleApp.Interfaces;
using Savanna.Core.Interfaces;
using Savanna.ConsoleApp.Views;
using Savanna.Core.Behaviors;
using Savanna.Core.Models;

namespace Savanna.Tests;

[TestFixture]
public class ConsoleViewTests
{
    [Test]
    public void Render_DisplaysFieldAnimalsCountsAndControls()
    {
        var terminal = new FakeConsoleTerminal();
        var output = new StringWriter();
        var view = new ConsoleView(terminal , output);
        var state = new SavannaState { Width = 3 , Height = 2 };
        var antelope = new Animal { AnimalId = "Antelope" , Position = new Position(1 , 0) };
        state.AnimalsByPosition.Add(antelope.Position , antelope);
        IAnimalBehavior[] behaviors = { new AntelopeBehavior() , new LionBehavior() };

        view.Render(state , behaviors , new SavannaSettings());

        Assert.That(output.ToString() , Does.Contain("A "));
        Assert.That(output.ToString() , Does.Contain("Antelope: 1"));
        Assert.That(output.ToString() , Does.Contain("Lion: 0"));
        Assert.That(output.ToString() , Does.Contain("A - Add Antelope"));
        Assert.That(output.ToString() , Does.Contain("L - Add Lion"));
        Assert.That(output.ToString() , Does.Contain("Enter - Run one round"));
        Assert.That(output.ToString() , Does.Contain("Q - Quit"));
        Assert.That(terminal.ClearScreenCalls , Is.EqualTo(1));
    }

    [Test]
    public void ReadKey_ReturnsKeyFromTerminal()
    {
        var terminal = new FakeConsoleTerminal(ConsoleKey.A);
        var view = new ConsoleView(terminal , new StringWriter());

        Assert.That(view.ReadKey() , Is.EqualTo(ConsoleKey.A));
    }

    [Test]
    public void DisplayMessage_WritesMessageToOutput()
    {
        var output = new StringWriter();
        var view = new ConsoleView(new FakeConsoleTerminal() , output);

        view.DisplayMessage("Simulation finished");

        Assert.That(output.ToString() , Does.Contain("Simulation finished"));
    }

    [Test]
    public void Constructor_NullTerminal_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new ConsoleView(null! , new StringWriter()));
    }
}

internal sealed class FakeConsoleTerminal(params ConsoleKey[] keys) : IConsoleTerminal
{
    private readonly Queue<ConsoleKey> _keys = new(keys);
    public int ClearScreenCalls { get; private set; }

    public ConsoleKey ReadKey() => _keys.Dequeue();

    public void ClearScreen() => ClearScreenCalls++;
}
