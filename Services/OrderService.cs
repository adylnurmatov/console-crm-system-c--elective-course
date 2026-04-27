using DataManager.Models;
using DataManager.Repositories;

namespace DataManager.Services;

public class OrderService
{
    private readonly OrderRepository _repo;

    public OrderService(OrderRepository repo) => _repo = repo;

    public void ShowMenu()
    {
        while (true)
        {
            ConsoleHelper.PrintMenu("Заказы Ozon (orders)", new[]
            {
                "Список всех",
                "Детали по ID",
                "Поиск (по номеру/товару/городу)",
                "Фильтр по статусу",
                "Добавить",
                "Редактировать",
                "Удалить"
            });

            var choice = ConsoleHelper.Ask("Выбор");
            switch (choice)
            {
                case "1": ListAll(); break;
                case "2": ShowDetails(); break;
                case "3": Search(); break;
                case "4": FilterByStatus(); break;
                case "5": Create(); break;
                case "6": Edit(); break;
                case "7": Remove(); break;
                case "0": return;
                default: ConsoleHelper.PrintError("Неверный выбор."); break;
            }
        }
    }

    private void ListAll()
    {
        var items = _repo.GetAll();
        ConsoleHelper.PrintHeader("Все заказы");
        ConsoleHelper.PrintList(items, "заказов");
    }

    private void ShowDetails()
    {
        var id = ConsoleHelper.AskInt("ID заказа");
        var order = _repo.GetById(id);
        if (order == null)
        {
            ConsoleHelper.PrintError($"Заказ #{id} не найден.");
            return;
        }

        ConsoleHelper.PrintHeader($"Заказ #{id}");
        Console.WriteLine($"  Номер заказа:     {order.OrderNumber}");
        Console.WriteLine($"  Отправление:      {order.ShipmentNumber}");
        Console.WriteLine($"  Статус:           {order.Status}");
        Console.WriteLine($"  Принят:           {order.AcceptedAt?.ToString("yyyy-MM-dd HH:mm") ?? "—"}");
        Console.WriteLine($"  Дата отгрузки:    {order.ShipmentDate?.ToString("yyyy-MM-dd HH:mm") ?? "—"}");
        Console.WriteLine($"  Дата доставки:    {order.DeliveryDate?.ToString("yyyy-MM-dd HH:mm") ?? "—"}");
        Console.WriteLine();
        Console.WriteLine($"  Товар:            {order.ProductName}");
        Console.WriteLine($"  Артикул:          {order.Article}");
        Console.WriteLine($"  OZON ID:          {order.OzonId}");
        Console.WriteLine($"  Количество:       {order.Quantity}");
        Console.WriteLine($"  Цена:             {order.FinalPrice:F2} {order.ProductCurrency}");
        Console.WriteLine($"  Цена до скидки:   {order.PriceBeforeDiscount?.ToString("F2") ?? "—"}");
        Console.WriteLine($"  Скидка:           {order.DiscountPercent ?? "—"} ({order.DiscountRub?.ToString("F2") ?? "—"} руб)");
        Console.WriteLine($"  Акции:            {order.Promotions ?? "—"}");
        Console.WriteLine();
        Console.WriteLine($"  Регион:           {order.DeliveryRegion ?? "—"}");
        Console.WriteLine($"  Город:            {order.DeliveryCity ?? "—"}");
        Console.WriteLine($"  Способ доставки:  {order.DeliveryMethod ?? "—"}");
        Console.WriteLine($"  Склад:            {order.ShipmentWarehouse ?? "—"}");
        Console.WriteLine($"  Сегмент:          {order.CustomerSegment ?? "—"}");
        Console.WriteLine($"  Оплата:           {order.PaymentMethod ?? "—"}");
    }

    private void Search()
    {
        var query = ConsoleHelper.Ask("Поиск");
        var items = _repo.Search(query);
        ConsoleHelper.PrintHeader($"Результаты: \"{query}\"");
        ConsoleHelper.PrintList(items, "заказов");
    }

    private void FilterByStatus()
    {
        var statuses = _repo.GetDistinctStatuses();
        ConsoleHelper.PrintHeader("Доступные статусы");
        for (int i = 0; i < statuses.Count; i++)
            Console.WriteLine($"  {i + 1}. {statuses[i]}");

        var idx = ConsoleHelper.AskInt("Номер статуса") - 1;
        if (idx < 0 || idx >= statuses.Count)
        {
            ConsoleHelper.PrintError("Неверный номер.");
            return;
        }

        var items = _repo.GetByStatus(statuses[idx]);
        ConsoleHelper.PrintHeader($"Заказы со статусом \"{statuses[idx]}\"");
        ConsoleHelper.PrintList(items, "заказов");
    }

    private void Create()
    {
        ConsoleHelper.PrintHeader("Новый заказ");
        var order = new Order
        {
            OrderNumber = ConsoleHelper.Ask("Номер заказа"),
            ShipmentNumber = ConsoleHelper.Ask("Номер отправления"),
            Status = ConsoleHelper.Ask("Статус"),
            ProductName = ConsoleHelper.Ask("Наименование товара"),
            FinalPrice = ConsoleHelper.AskDecimal("Цена"),
            ProductCurrency = ConsoleHelper.Ask("Валюта (KGS/RUB/...)"),
            Quantity = ConsoleHelper.AskInt("Количество"),
            Article = ConsoleHelper.Ask("Артикул"),
            OzonId = ConsoleHelper.Ask("OZON ID"),
            ShipmentAmount = ConsoleHelper.AskDecimal("Сумма отправления"),
            ShipmentCurrency = ConsoleHelper.Ask("Валюта отправления"),
            DeliveryRegion = ConsoleHelper.Ask("Регион доставки"),
            DeliveryCity = ConsoleHelper.Ask("Город доставки"),
            DeliveryMethod = ConsoleHelper.Ask("Способ доставки"),
            PaymentMethod = ConsoleHelper.Ask("Способ оплаты"),
        };

        var id = _repo.Add(order);
        ConsoleHelper.PrintSuccess($"Заказ создан с ID={id}");
    }

    private void Edit()
    {
        var id = ConsoleHelper.AskInt("ID заказа для редактирования");
        var order = _repo.GetById(id);
        if (order == null)
        {
            ConsoleHelper.PrintError($"Заказ #{id} не найден.");
            return;
        }

        ConsoleHelper.PrintHeader($"Редактирование заказа #{id}");
        Console.WriteLine("  (Enter — оставить текущее значение)\n");

        var input = ConsoleHelper.Ask($"Статус [{order.Status}]");
        if (!string.IsNullOrEmpty(input)) order.Status = input;

        input = ConsoleHelper.Ask($"Товар [{order.ProductName}]");
        if (!string.IsNullOrEmpty(input)) order.ProductName = input;

        input = ConsoleHelper.Ask($"Цена [{order.FinalPrice:F2}]");
        if (!string.IsNullOrEmpty(input) && decimal.TryParse(input, out var price)) order.FinalPrice = price;

        input = ConsoleHelper.Ask($"Количество [{order.Quantity}]");
        if (!string.IsNullOrEmpty(input) && int.TryParse(input, out var qty)) order.Quantity = qty;

        input = ConsoleHelper.Ask($"Город [{order.DeliveryCity ?? "—"}]");
        if (!string.IsNullOrEmpty(input)) order.DeliveryCity = input;

        input = ConsoleHelper.Ask($"Регион [{order.DeliveryRegion ?? "—"}]");
        if (!string.IsNullOrEmpty(input)) order.DeliveryRegion = input;

        input = ConsoleHelper.Ask($"Способ оплаты [{order.PaymentMethod ?? "—"}]");
        if (!string.IsNullOrEmpty(input)) order.PaymentMethod = input;

        if (_repo.Update(order))
            ConsoleHelper.PrintSuccess("Заказ обновлён.");
        else
            ConsoleHelper.PrintError("Не удалось обновить.");
    }

    private void Remove()
    {
        var id = ConsoleHelper.AskInt("ID заказа для удаления");
        var order = _repo.GetById(id);
        if (order == null)
        {
            ConsoleHelper.PrintError($"Заказ #{id} не найден.");
            return;
        }

        Console.WriteLine($"  {order}");
        if (!ConsoleHelper.Confirm("Удалить этот заказ?"))
            return;

        if (_repo.Delete(id))
            ConsoleHelper.PrintSuccess("Заказ удалён.");
        else
            ConsoleHelper.PrintError("Не удалось удалить.");
    }
}
