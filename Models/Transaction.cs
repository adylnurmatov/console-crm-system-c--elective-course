namespace DataManager.Models;

public class Transaction
{
    public int Id { get; set; }
    public int RecordId { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string? Notes { get; set; }

    public Customer? Customer { get; set; }

    public override string ToString()
    {
        var customerInfo = Customer != null ? Customer.FullName : $"customer_id={CustomerId}";
        var notes = string.IsNullOrEmpty(Notes) ? "" : $" | {Notes}";
        return $"[{Id}] {Date:yyyy-MM-dd} | {Amount:F2} {Currency} | {customerInfo}{notes}";
    }
}
