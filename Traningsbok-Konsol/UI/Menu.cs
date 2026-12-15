using System.IO;

namespace Traningsbok.UI;

/// <summary>
/// En återanvändbar konsolmeny. Varje val är en text och en metod som körs.
/// Menyn fångar fel för att kunna visa begripliga felmeddelanden.
/// </summary>
public class Menu
{
    private readonly string _title;
    private readonly string _exitLabel;
    private readonly Func<string>? _statusText;

    private readonly List<(string Key, string Label, Action Action)> _items = new();

    public Menu(string title, string exitLabel = "Tillbaka",
        Func<string>? statusText = null)
    {
        _title = title;
        _exitLabel = exitLabel;
        _statusText = statusText;
    }

    public Menu Add(string key, string label, Action action)
    {
        _items.Add((key, label, action));
        return this;
    }

    /// <summary>Visar menyn tills användaren väljer 0.</summary>
    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {_title} ===");
            foreach (var item in _items)
            {
                Console.WriteLine($"{item.Key}. {item.Label}");
            }
            Console.WriteLine($"0. {_exitLabel}");

            if (_statusText is not null)
            {
                // Statustexten kan göra databasuppslag och behöver därför samma felhantering som menyvalen.
                RunSafely(() => Console.WriteLine(_statusText()));
            }

            string choice = ConsoleInput.ReadText("Val");
            if (choice == "0")
            {
                return;
            }

            var selected = _items.FirstOrDefault(i => i.Key == choice);
            if (selected.Action is null)
            {
                Console.WriteLine("Okänt val, försök igen.");
                continue;
            }

            RunSafely(selected.Action);
        }
    }

    private static void RunSafely(Action action)
    {
        try
        {
            action();
        }
        catch (EndOfStreamException)
        {
            // Låt Program.cs hantera avslutad indata.
            throw;
        }
        catch (ArgumentException ex)
        {
            ConsoleInput.WriteWarning(ex.Message);
        }
        catch (Exception)
        {
            ConsoleInput.WriteWarning(
                "Ett oväntat fel inträffade. Försök igen. " +
                "Om problemet kvarstår, starta om programmet.");
        }
    }
}