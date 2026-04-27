namespace DataManager.Models;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string ShipmentNumber { get; set; } = string.Empty;
    public DateTime? AcceptedAt { get; set; }
    public DateTime? ShipmentDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? DeliveryDate { get; set; }
    public decimal ShipmentAmount { get; set; }
    public string? ShipmentCurrency { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? OzonId { get; set; }
    public string? Article { get; set; }
    public decimal FinalPrice { get; set; }
    public string? ProductCurrency { get; set; }
    public int Quantity { get; set; }
    public decimal? DeliveryCost { get; set; }
    public string? RelatedShipments { get; set; }
    public string? Buyout { get; set; }
    public decimal? PriceBeforeDiscount { get; set; }
    public string? DiscountPercent { get; set; }
    public decimal? DiscountRub { get; set; }
    public string? Promotions { get; set; }
    public decimal? VolumeWeightKg { get; set; }
    public string? ShipmentCluster { get; set; }
    public string? DeliveryCluster { get; set; }
    public string? ShipmentWarehouse { get; set; }
    public string? DeliveryRegion { get; set; }
    public string? DeliveryCity { get; set; }
    public string? DeliveryMethod { get; set; }
    public string? CustomerSegment { get; set; }
    public string? LegalEntity { get; set; }
    public string? PaymentMethod { get; set; }
    public string? JewelryBarcode { get; set; }

    public override string ToString()
    {
        var delivery = DeliveryDate.HasValue ? DeliveryDate.Value.ToString("yyyy-MM-dd") : "—";
        var city = DeliveryCity ?? "—";
        return $"[{Id}] {OrderNumber} | {Status} | {ProductName} | {FinalPrice:F2} {ProductCurrency} | {city} | Доставка: {delivery}";
    }
}
