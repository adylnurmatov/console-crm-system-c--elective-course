using DataManager.Database;
using DataManager.Repositories;
using DataManager.Services;

namespace DataManager;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔═══════════════════════════════════════════╗");
        Console.WriteLine("║   Добро пожаловать в crm-систему          ║");
        Console.WriteLine("╚═══════════════════════════════════════════╝");
        Console.ResetColor();

        var connectionString = args.Length > 0
            ? args[0]
            : "Host=localhost;Port=5432;Database=crm-system-elective-course;Username=postgres;Password=1234";

        Console.WriteLine($"\nПодключение к БД...");
        var db = new DbConnectionProvider(connectionString);

        if (!db.TestConnection())
        {
            ConsoleHelper.PrintError("Не удалось подключиться к PostgreSQL.");
            ConsoleHelper.PrintError("Убедитесь, что БД запущена и выполнен migration.sql.");
            ConsoleHelper.PrintError("Или передайте строку подключения аргументом:");
            ConsoleHelper.PrintError("  dotnet run -- \"Host=...;Database=...;Username=...;Password=...\"");
            return;
        }

        ConsoleHelper.PrintSuccess("Подключено!\n");

        var customerRepo = new CustomerRepository(db);
        var transactionRepo = new TransactionRepository(db);
        var orderRepo = new OrderRepository(db);

        var customerService = new CustomerService(customerRepo);
        var transactionService = new TransactionService(transactionRepo);
        var orderService = new OrderService(orderRepo);

        while (true)
        {
            ConsoleHelper.PrintMenu("Главное меню", new[]
            {
                "Покупатели (customers)",
                "Транзакции (transactions)",
                "Заказы Ozon (orders)"
            });

            Console.WriteLine();
            var choice = ConsoleHelper.Ask("Выбор");

            switch (choice)
            {
                case "1":
                    customerService.ShowMenu();
                    break;
                case "2":
                    transactionService.ShowMenu();
                    break;
                case "3":
                    orderService.ShowMenu();
                    break;
                case "0":
                    ConsoleHelper.PrintSuccess("\nДо свидания!");
                    return;
                default:
                    ConsoleHelper.PrintError("Неверный выбор.");
                    break;
            }
        }
    }
}
