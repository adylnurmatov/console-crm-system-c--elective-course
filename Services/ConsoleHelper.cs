namespace DataManager.Services;

public static class ConsoleHelper
{
    public static void PrintHeader(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n═══ {title} ═══");
        Console.ResetColor();
    }

    public static void PrintSuccess(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(msg);
        Console.ResetColor();
    }

    public static void PrintError(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(msg);
        Console.ResetColor();
    }

    public static void PrintWarning(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(msg);
        Console.ResetColor();
    }

    public static void PrintCount(int count, string entity)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  Найдено: {count} {entity}");
        Console.ResetColor();
    }

    public static string Ask(string prompt)
    {
        Console.Write($"{prompt}: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static int AskInt(string prompt)
    {
        while (true)
        {
            var input = Ask(prompt);
            if (int.TryParse(input, out int result))
                return result;
            PrintError("Введите целое число.");
        }
    }

    public static decimal AskDecimal(string prompt)
    {
        while (true)
        {
            var input = Ask(prompt);
            if (decimal.TryParse(input, out decimal result))
                return result;
            PrintError("Введите число.");
        }
    }

    public static DateTime AskDate(string prompt)
    {
        while (true)
        {
            var input = Ask($"{prompt} (yyyy-MM-dd)");
            if (DateTime.TryParse(input, out DateTime result))
                return result;
            PrintError("Неверный формат даты. Используйте yyyy-MM-dd.");
        }
    }

    public static bool Confirm(string prompt)
    {
        Console.Write($"{prompt} (y/n): ");
        var input = Console.ReadLine()?.Trim().ToLower();
        return input == "y" || input == "да" || input == "yes";
    }

    public static void PrintMenu(string title, string[] items)
    {
        PrintHeader(title);
        for (int i = 0; i < items.Length; i++)
            Console.WriteLine($"  {i + 1}. {items[i]}");
        Console.WriteLine($"  0. Назад");
    }

    public static void PrintList<T>(List<T> items, string entityName)
    {
        if (items.Count == 0)
        {
            PrintWarning($"  {entityName} не найдены.");
            return;
        }
        PrintCount(items.Count, entityName);
        foreach (var item in items)
            Console.WriteLine($"  {item}");
    }
}
