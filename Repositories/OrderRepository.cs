using DataManager.Database;
using DataManager.Models;
using Npgsql;

namespace DataManager.Repositories;

public class OrderRepository : IRepository<Order>
{
    private readonly DbConnectionProvider _db;

    public OrderRepository(DbConnectionProvider db) => _db = db;

    public List<Order> GetAll()
    {
        var list = new List<Order>();
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand("SELECT * FROM orders ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public Order? GetById(int id)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand("SELECT * FROM orders WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public int Add(Order entity)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            INSERT INTO orders (order_number, shipment_number, accepted_at, shipment_date,
                status, delivery_date, shipment_amount, shipment_currency,
                product_name, ozon_id, article, final_price, product_currency,
                quantity, delivery_cost, price_before_discount, discount_percent,
                discount_rub, promotions, volume_weight_kg, shipment_cluster,
                delivery_cluster, shipment_warehouse, delivery_region, delivery_city,
                delivery_method, customer_segment, legal_entity, payment_method)
            VALUES (@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12,@p13,
                @p14,@p15,@p16,@p17,@p18,@p19,@p20,@p21,@p22,@p23,@p24,@p25,
                @p26,@p27,@p28,@p29)
            RETURNING id", conn);
        AddParams(cmd, entity);
        return (int)cmd.ExecuteScalar()!;
    }

    public bool Update(Order entity)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            UPDATE orders SET
                order_number=@p1, shipment_number=@p2, accepted_at=@p3, shipment_date=@p4,
                status=@p5, delivery_date=@p6, shipment_amount=@p7, shipment_currency=@p8,
                product_name=@p9, ozon_id=@p10, article=@p11, final_price=@p12,
                product_currency=@p13, quantity=@p14, delivery_cost=@p15,
                price_before_discount=@p16, discount_percent=@p17, discount_rub=@p18,
                promotions=@p19, volume_weight_kg=@p20, shipment_cluster=@p21,
                delivery_cluster=@p22, shipment_warehouse=@p23, delivery_region=@p24,
                delivery_city=@p25, delivery_method=@p26, customer_segment=@p27,
                legal_entity=@p28, payment_method=@p29
            WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", entity.Id);
        AddParams(cmd, entity);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand("DELETE FROM orders WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<Order> Search(string query)
    {
        var list = new List<Order>();
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            SELECT * FROM orders
            WHERE order_number ILIKE @q OR product_name ILIKE @q
                OR delivery_city ILIKE @q OR article ILIKE @q
            ORDER BY id", conn);
        cmd.Parameters.AddWithValue("q", $"%{query}%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public List<Order> GetByStatus(string status)
    {
        var list = new List<Order>();
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(
            "SELECT * FROM orders WHERE status = @s ORDER BY id", conn);
        cmd.Parameters.AddWithValue("s", status);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }
    
    public List<string> GetDistinctStatuses()
    {
        var list = new List<string>();
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(
            "SELECT DISTINCT status FROM orders ORDER BY status", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(reader.GetString(0));
        return list;
    }

    private static void AddParams(NpgsqlCommand cmd, Order o)
    {
        cmd.Parameters.AddWithValue("p1", o.OrderNumber);
        cmd.Parameters.AddWithValue("p2", o.ShipmentNumber);
        cmd.Parameters.AddWithValue("p3", (object?)o.AcceptedAt ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p4", (object?)o.ShipmentDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p5", o.Status);
        cmd.Parameters.AddWithValue("p6", (object?)o.DeliveryDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p7", o.ShipmentAmount);
        cmd.Parameters.AddWithValue("p8", (object?)o.ShipmentCurrency ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p9", o.ProductName);
        cmd.Parameters.AddWithValue("p10", (object?)o.OzonId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p11", (object?)o.Article ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p12", o.FinalPrice);
        cmd.Parameters.AddWithValue("p13", (object?)o.ProductCurrency ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p14", o.Quantity);
        cmd.Parameters.AddWithValue("p15", (object?)o.DeliveryCost ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p16", (object?)o.PriceBeforeDiscount ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p17", (object?)o.DiscountPercent ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p18", (object?)o.DiscountRub ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p19", (object?)o.Promotions ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p20", (object?)o.VolumeWeightKg ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p21", (object?)o.ShipmentCluster ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p22", (object?)o.DeliveryCluster ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p23", (object?)o.ShipmentWarehouse ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p24", (object?)o.DeliveryRegion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p25", (object?)o.DeliveryCity ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p26", (object?)o.DeliveryMethod ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p27", (object?)o.CustomerSegment ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p28", (object?)o.LegalEntity ?? DBNull.Value);
        cmd.Parameters.AddWithValue("p29", (object?)o.PaymentMethod ?? DBNull.Value);
    }

    private static Order Map(NpgsqlDataReader r)
    {
        int Col(string name) => r.GetOrdinal(name);
        string? NullStr(string name) => r.IsDBNull(Col(name)) ? null : r.GetString(Col(name));
        decimal? NullDec(string name) => r.IsDBNull(Col(name)) ? null : r.GetDecimal(Col(name));
        DateTime? NullDt(string name) => r.IsDBNull(Col(name)) ? null : r.GetDateTime(Col(name));

        return new Order
        {
            Id = r.GetInt32(Col("id")),
            OrderNumber = r.GetString(Col("order_number")),
            ShipmentNumber = r.GetString(Col("shipment_number")),
            AcceptedAt = NullDt("accepted_at"),
            ShipmentDate = NullDt("shipment_date"),
            Status = r.GetString(Col("status")),
            DeliveryDate = NullDt("delivery_date"),
            ShipmentAmount = r.GetDecimal(Col("shipment_amount")),
            ShipmentCurrency = NullStr("shipment_currency"),
            ProductName = r.GetString(Col("product_name")),
            OzonId = NullStr("ozon_id"),
            Article = NullStr("article"),
            FinalPrice = r.GetDecimal(Col("final_price")),
            ProductCurrency = NullStr("product_currency"),
            Quantity = r.GetInt32(Col("quantity")),
            DeliveryCost = NullDec("delivery_cost"),
            PriceBeforeDiscount = NullDec("price_before_discount"),
            DiscountPercent = NullStr("discount_percent"),
            DiscountRub = NullDec("discount_rub"),
            Promotions = NullStr("promotions"),
            VolumeWeightKg = NullDec("volume_weight_kg"),
            ShipmentCluster = NullStr("shipment_cluster"),
            DeliveryCluster = NullStr("delivery_cluster"),
            ShipmentWarehouse = NullStr("shipment_warehouse"),
            DeliveryRegion = NullStr("delivery_region"),
            DeliveryCity = NullStr("delivery_city"),
            DeliveryMethod = NullStr("delivery_method"),
            CustomerSegment = NullStr("customer_segment"),
            LegalEntity = NullStr("legal_entity"),
            PaymentMethod = NullStr("payment_method"),
            JewelryBarcode = NullStr("jewelry_barcode"),
        };
    }
}
