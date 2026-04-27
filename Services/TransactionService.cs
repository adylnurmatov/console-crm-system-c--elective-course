using DataManager.Models;
using DataManager.Repositories;

namespace DataManager.Services;

public class TransactionService
{
    private readonly TransactionRepository _repo;

    public TransactionService(TransactionRepository repo) => _repo = repo;

    public void ShowMenu()
    {
        while (true)
        {
            ConsoleHelper.PrintMenu("Транзакции (transactions)", new[]
            {
                "Список всех",
                "Детали по ID (+ товары + оплата)",
                "Фильтр по дате",
                "Добавить",
                "Редактировать",
                "Удалить"
            });

            var choice = ConsoleHelper.Ask("Выбор");
            switch (choice)
            {
                case "1": ListAll(); break;
                case "2": ShowDetails(); break;
                case "3": FilterByDate(); break;
                case "4": Create(); break;
                case "5": Edit(); break;
                case "6": Remove(); break;
                case "0": return;
                default: ConsoleHelper.PrintError("Неверный выбор."); break;
            }
        }
    }

    private void ListAll()
    {
        var items = _repo.GetAll();
        ConsoleHelper.PrintHeader("Все транзакции");
        ConsoleHelper.PrintList(items, "транзакций");
    }

    private void ShowDetails()
    {
        var id = ConsoleHelper.AskInt("ID транзакции");
        var tx = _repo.GetById(id);
        if (tx == null)
        {
            ConsoleHelper.PrintError($"Транзакция #{id} не найдена.");
            return;
        }

        ConsoleHelper.PrintHeader($"Транзакция #{id}");
        Console.WriteLine($"  Дата:     {tx.Date:yyyy-MM-dd}");
        Console.WriteLine($"  Сумма:    {tx.Amount:F2} {tx.Currency}");
        Console.WriteLine($"  Клиент:   {tx.Customer?.FullName ?? "—"} ({tx.Customer?.Email ?? "—"})");
        Console.WriteLine($"  Заметки:  {tx.Notes ?? "—"}");

        // Товары
        var items = _repo.GetItems(id);
        Console.WriteLine($"\n  Товары ({items.Count}):");
        foreach (var item in items)
            Console.WriteLine($"    {item}");

        // Оплата
        var payment = _repo.GetPayment(id);
        if (payment != null)
            Console.WriteLine($"\n  {payment}");
    }

    private void FilterByDate()
    {
        var from = ConsoleHelper.AskDate("Дата от");
        var to = ConsoleHelper.AskDate("Дата до");
        var items = _repo.GetByDateRange(from, to);
        ConsoleHelper.PrintHeader($"Транзакции с {from:yyyy-MM-dd} по {to:yyyy-MM-dd}");
        ConsoleHelper.PrintList(items, "транзакций");
    }

    private void Create()
    {
        ConsoleHelper.PrintHeader("Новая транзакция");
        var tx = new Transaction
        {
            RecordId = ConsoleHelper.AskInt("Record ID"),
            Date = ConsoleHelper.AskDate("Дата"),
            Amount = ConsoleHelper.AskDecimal("Сумма"),
            Currency = ConsoleHelper.Ask("Валюта (USD/KGS/...)"),
            CustomerId = ConsoleHelper.AskInt("ID покупателя"),
            Notes = ConsoleHelper.Ask("Заметки (или Enter)"),
        };
        if (string.IsNullOrEmpty(tx.Notes)) tx.Notes = null;

        var id = _repo.Add(tx);
        ConsoleHelper.PrintSuccess($"Транзакция создана с ID={id}");
    }

    private void Edit()
    {
        var id = ConsoleHelper.AskInt("ID транзакции для редактирования");
        var tx = _repo.GetById(id);
        if (tx == null)
        {
            ConsoleHelper.PrintError($"Транзакция #{id} не найдена.");
            return;
        }

        ConsoleHelper.PrintHeader($"Редактирование транзакции #{id}");
        Console.WriteLine("  (Enter — оставить текущее значение)\n");

        var input = ConsoleHelper.Ask($"Сумма [{tx.Amount:F2}]");
        if (!string.IsNullOrEmpty(input) && decimal.TryParse(input, out var amt)) tx.Amount = amt;

        input = ConsoleHelper.Ask($"Валюта [{tx.Currency}]");
        if (!string.IsNullOrEmpty(input)) tx.Currency = input;

        input = ConsoleHelper.Ask($"ID покупателя [{tx.CustomerId}]");
        if (!string.IsNullOrEmpty(input) && int.TryParse(input, out var cid)) tx.CustomerId = cid;

        input = ConsoleHelper.Ask($"Заметки [{tx.Notes ?? "—"}]");
        if (!string.IsNullOrEmpty(input)) tx.Notes = input;

        if (_repo.Update(tx))
            ConsoleHelper.PrintSuccess("Транзакция обновлена.");
        else
            ConsoleHelper.PrintError("Не удалось обновить.");
    }

    private void Remove()
    {
        var id = ConsoleHelper.AskInt("ID транзакции для удаления");
        var tx = _repo.GetById(id);
        if (tx == null)
        {
            ConsoleHelper.PrintError($"Транзакция #{id} не найдена.");
            return;
        }

        Console.WriteLine($"  {tx}");
        if (!ConsoleHelper.Confirm("Удалить эту транзакцию (с товарами и оплатой)?"))
            return;

        if (_repo.Delete(id))
            ConsoleHelper.PrintSuccess("Транзакция удалена.");
        else
            ConsoleHelper.PrintError("Не удалось удалить.");
    }
}
