namespace DataManager.Models;

public class Payment
{
    public int Id { get; set; }
    public int TransactionId { get; set; }
    public string Method { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? CardType { get; set; }
    public string? Last4 { get; set; }
    public string? PaypalTxId { get; set; }
    public string? Reference { get; set; }
    public string? GiftCard { get; set; }

    public override string ToString()
    {
        var detail = Method switch
        {
            "credit_card" => $"{CardType} ****{Last4}",
            "paypal" => $"PayPal {PaypalTxId}",
            "bank_transfer" => $"Банк. перевод {Reference}",
            "gift_card" => $"Подарочная карта {GiftCard}",
            _ => Method
        };
        return $"  Оплата: {detail} [{Status}]";
    }
}
