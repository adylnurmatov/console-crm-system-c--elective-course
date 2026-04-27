using DataManager.Models;
using DataManager.Repositories;

namespace DataManager.Services;

public class CustomerService
{
    private readonly CustomerRepository _repo;

    public CustomerService(CustomerRepository repo) => _repo = repo;

    public void ShowMenu()
    {
        while (true)
        {
            ConsoleHelper.PrintMenu("Покупатели (customers)", new[]
            {
                "Список всех",
                "Найти по ID",
                "Поиск по имени/email/городу",
                "Добавить",
                "Редактировать",
                "Удалить"
            });

            var choice = ConsoleHelper.Ask("Выбор");
            switch (choice)
            {
                case "1": ListAll(); break;
                case "2": FindById(); break;
                case "3": Search(); break;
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
        ConsoleHelper.PrintHeader("Все покупатели");
        ConsoleHelper.PrintList(items, "покупателей");
    }

    private void FindById()
    {
        var id = ConsoleHelper.AskInt("ID покупателя");
        var item = _repo.GetById(id);
        if (item == null)
        {
            ConsoleHelper.PrintError($"Покупатель #{id} не найден.");
            return;
        }
        ConsoleHelper.PrintHeader($"Покупатель #{id}");
        Console.WriteLine($"  Имя:    {item.FirstName}");
        Console.WriteLine($"  Фамилия: {item.LastName}");
        Console.WriteLine($"  Email:  {item.Email}");
        Console.WriteLine($"  Адрес:  {item.Street}, {item.City}, {item.PostalCode}, {item.Country}");
    }

    private void Search()
    {
        var query = ConsoleHelper.Ask("Поиск");
        var items = _repo.Search(query);
        ConsoleHelper.PrintHeader($"Результаты поиска: \"{query}\"");
        ConsoleHelper.PrintList(items, "покупателей");
    }

    private void Create()
    {
        ConsoleHelper.PrintHeader("Новый покупатель");
        var customer = new Customer
        {
            FirstName = ConsoleHelper.Ask("Имя"),
            LastName = ConsoleHelper.Ask("Фамилия"),
            Email = ConsoleHelper.Ask("Email"),
            Street = ConsoleHelper.Ask("Улица"),
            City = ConsoleHelper.Ask("Город"),
            PostalCode = ConsoleHelper.Ask("Индекс"),
            Country = ConsoleHelper.Ask("Страна"),
        };

        var id = _repo.Add(customer);
        ConsoleHelper.PrintSuccess($"Покупатель создан с ID={id}");
    }

    private void Edit()
    {
        var id = ConsoleHelper.AskInt("ID покупателя для редактирования");
        var customer = _repo.GetById(id);
        if (customer == null)
        {
            ConsoleHelper.PrintError($"Покупатель #{id} не найден.");
            return;
        }

        ConsoleHelper.PrintHeader($"Редактирование #{id} ({customer.FullName})");
        Console.WriteLine("  (Enter — оставить текущее значение)\n");

        var input = ConsoleHelper.Ask($"Имя [{customer.FirstName}]");
        if (!string.IsNullOrEmpty(input)) customer.FirstName = input;

        input = ConsoleHelper.Ask($"Фамилия [{customer.LastName}]");
        if (!string.IsNullOrEmpty(input)) customer.LastName = input;

        input = ConsoleHelper.Ask($"Email [{customer.Email}]");
        if (!string.IsNullOrEmpty(input)) customer.Email = input;

        input = ConsoleHelper.Ask($"Улица [{customer.Street}]");
        if (!string.IsNullOrEmpty(input)) customer.Street = input;

        input = ConsoleHelper.Ask($"Город [{customer.City}]");
        if (!string.IsNullOrEmpty(input)) customer.City = input;

        input = ConsoleHelper.Ask($"Индекс [{customer.PostalCode}]");
        if (!string.IsNullOrEmpty(input)) customer.PostalCode = input;

        input = ConsoleHelper.Ask($"Страна [{customer.Country}]");
        if (!string.IsNullOrEmpty(input)) customer.Country = input;

        if (_repo.Update(customer))
            ConsoleHelper.PrintSuccess("Покупатель обновлён.");
        else
            ConsoleHelper.PrintError("Не удалось обновить.");
    }

    private void Remove()
    {
        var id = ConsoleHelper.AskInt("ID покупателя для удаления");
        var customer = _repo.GetById(id);
        if (customer == null)
        {
            ConsoleHelper.PrintError($"Покупатель #{id} не найден.");
            return;
        }

        if (!ConsoleHelper.Confirm($"Удалить {customer.FullName}?"))
            return;

        if (_repo.Delete(id))
            ConsoleHelper.PrintSuccess("Покупатель удалён.");
        else
            ConsoleHelper.PrintError("Не удалось удалить.");
    }
}
