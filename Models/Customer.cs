namespace DataManager.Models;

public class Customer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    public override string ToString()
    {
        return $"[{Id}] {FullName} | {Email} | {City}, {Country}";
    }
}
