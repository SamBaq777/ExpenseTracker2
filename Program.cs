using Spectre.Console;
using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Detta är en ändring för att skapa en pull request

        // Test commit for feature branch
        // Test commit for PR

        // 1. Ladda JSON från fil
        var expenses = JsonStorage.Load();

        // 2. Koppla listan till DataStore
        var expenseStore = new DataStore<Expense>();
        foreach (var e in expenses)
            expenseStore.Add(e);

        bool running = true;

        while (running)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Välj ett alternativ[/]")
                    .AddChoices(new[]
                    {
                        "Lägg till utgift",
                        "Visa alla utgifter",
                        "Uppdatera utgift",
                        "Ta bort utgift",
                        "Avsluta"
                    }));

            switch (choice)
            {
                case "Lägg till utgift":
                    CreateExpense(expenseStore);
                    break;

                case "Visa alla utgifter":
                    ShowExpenses(expenseStore);
                    break;

                case "Uppdatera utgift":
                    UpdateExpense(expenseStore);
                    break;

                case "Ta bort utgift":
                    DeleteExpense(expenseStore);
                    break;

                case "Avsluta":
                    running = false;
                    break;
            }

            // Spara efter varje ändring
            JsonStorage.Save(expenseStore.GetAll());
        }
    }

    // ---------------------------------------------------------
    // CRUD-METODER (Create, Read, Update, Delete)
    // ---------------------------------------------------------

    static void CreateExpense(DataStore<Expense> store)
    {
        string title = AnsiConsole.Ask<string>("Titel:");
        decimal amount = AnsiConsole.Ask<decimal>("Belopp:");
        string category = AnsiConsole.Ask<string>("Kategori:");
        DateTime date = AnsiConsole.Ask<DateTime>("Datum (YYYY-MM-DD):");

        store.Add(new Expense
        {
            Title = title,
            Amount = amount,
            Category = category,
            Date = date
        });

        AnsiConsole.MarkupLine("[green]Utgift tillagd![/]");
    }

    static void ShowExpenses(DataStore<Expense> store)
    {
        var expenses = store.GetAll();

        if (expenses.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]Inga utgifter hittades.[/]");
            return;
        }

        var table = new Table();
        table.AddColumn("Titel");
        table.AddColumn("Belopp");
        table.AddColumn("Kategori");
        table.AddColumn("Datum");

        foreach (var e in expenses)
        {
            table.AddRow(e.Title, e.Amount.ToString(), e.Category, e.Date.ToShortDateString());
        }

        AnsiConsole.Write(table);
    }

    static void UpdateExpense(DataStore<Expense> store)
    {
        var expenses = store.GetAll();

        if (expenses.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]Inga utgifter att uppdatera.[/]");
            return;
        }

        var titles = expenses.Select(e => e.Title).ToList();

        string selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Välj utgift att uppdatera")
                .AddChoices(titles));

        var expense = store.Find(e => e.Title == selected);

        expense.Title = AnsiConsole.Ask<string>($"Ny titel ({expense.Title}):", expense.Title);
        expense.Amount = AnsiConsole.Ask<decimal>($"Nytt belopp ({expense.Amount}):", expense.Amount);
        expense.Category = AnsiConsole.Ask<string>($"Ny kategori ({expense.Category}):", expense.Category);
        expense.Date = AnsiConsole.Ask<DateTime>($"Nytt datum ({expense.Date.ToShortDateString()}):", expense.Date);

        AnsiConsole.MarkupLine("[green]Utgift uppdaterad![/]");
    }

    static void DeleteExpense(DataStore<Expense> store)
    {
        var expenses = store.GetAll();

        if (expenses.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]Inga utgifter att ta bort.[/]");
            return;
        }

        var titles = expenses.Select(e => e.Title).ToList();

        string selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Välj utgift att ta bort")
                .AddChoices(titles));

        var expense = store.Find(e => e.Title == selected);

        store.Remove(expense);

        AnsiConsole.MarkupLine("[green]Utgift borttagen![/]");
    }
}
