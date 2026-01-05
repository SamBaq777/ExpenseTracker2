using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public static class JsonStorage
{
    private static readonly string filePath = "expenses.json";

    public static List<Expense> Load()
    {
        try
        {
            if (!File.Exists(filePath))
                return new List<Expense>();

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Expense>>(json) ?? new List<Expense>();
        }
        catch
        {
            Console.WriteLine("Fel: Kunde inte läsa JSON-filen. Skapar ny tom lista.");
            return new List<Expense>();
        }
    }

    public static void Save(List<Expense> expenses)
    {
        try
        {
            string json = JsonSerializer.Serialize(expenses, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        catch
        {
            Console.WriteLine("Fel: Kunde inte spara JSON-filen.");
        }
    }
}
