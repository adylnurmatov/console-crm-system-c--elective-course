using DataManager.Database;
using DataManager.Models;
using Npgsql;

namespace DataManager.Repositories;

public class TransactionRepository : IRepository<Transaction>
{
    private readonly DbConnectionProvider _db;

    public TransactionRepository(DbConnectionProvider db) => _db = db;

    public List<Transaction> GetAll()
    {
        var list = new List<Transaction>();
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            SELECT t.*, c.first_name, c.last_name, c.email
            FROM transactions t
            LEFT JOIN customers c ON c.id = t.customer_id
            ORDER BY t.id", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapWithCustomer(reader));
        return list;
    }

    public Transaction? GetById(int id)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            SELECT t.*, c.first_name, c.last_name, c.email
            FROM transactions t
            LEFT JOIN customers c ON c.id = t.customer_id
            WHERE t.id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapWithCustomer(reader) : null;
    }

    public int Add(Transaction entity)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            INSERT INTO transactions (record_id, date, amount, currency, customer_id, notes)
            VALUES (@rid, @date, @amount, @currency, @cid, @notes)
            RETURNING id", conn);
        cmd.Parameters.AddWithValue("rid", entity.RecordId);
        cmd.Parameters.AddWithValue("date", entity.Date);
        cmd.Parameters.AddWithValue("amount", entity.Amount);
        cmd.Parameters.AddWithValue("currency", entity.Currency);
        cmd.Parameters.AddWithValue("cid", entity.CustomerId);
        cmd.Parameters.AddWithValue("notes", (object?)entity.Notes ?? DBNull.Value);
        return (int)cmd.ExecuteScalar()!;
    }

    public bool Update(Transaction entity)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            UPDATE transactions SET record_id=@rid, date=@date, amount=@amount,
            currency=@currency, customer_id=@cid, notes=@notes
            WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", entity.Id);
        cmd.Parameters.AddWithValue("rid", entity.RecordId);
        cmd.Parameters.AddWithValue("date", entity.Date);
        cmd.Parameters.AddWithValue("amount", entity.Amount);
        cmd.Parameters.AddWithValue("currency", entity.Currency);
        cmd.Parameters.AddWithValue("cid", entity.CustomerId);
        cmd.Parameters.AddWithValue("notes", (object?)entity.Notes ?? DBNull.Value);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand("DELETE FROM transactions WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<TransactionItem> GetItems(int transactionId)
    {
        var list = new List<TransactionItem>();
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(
            "SELECT * FROM transaction_items WHERE transaction_id = @tid ORDER BY id", conn);
        cmd.Parameters.AddWithValue("tid", transactionId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new TransactionItem
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                TransactionId = reader.GetInt32(reader.GetOrdinal("transaction_id")),
                Sku = reader.GetString(reader.GetOrdinal("sku")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Quantity = reader.GetInt32(reader.GetOrdinal("quantity")),
                Price = reader.GetDecimal(reader.GetOrdinal("price")),
            });
        }
        return list;
    }
    
    public Payment? GetPayment(int transactionId)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(
            "SELECT * FROM payments WHERE transaction_id = @tid", conn);
        cmd.Parameters.AddWithValue("tid", transactionId);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        return new Payment
        {
            Id = reader.GetInt32(reader.GetOrdinal("id")),
            TransactionId = reader.GetInt32(reader.GetOrdinal("transaction_id")),
            Method = reader.GetString(reader.GetOrdinal("method")),
            Status = reader.GetString(reader.GetOrdinal("status")),
            CardType = reader.IsDBNull(reader.GetOrdinal("card_type")) ? null : reader.GetString(reader.GetOrdinal("card_type")),
            Last4 = reader.IsDBNull(reader.GetOrdinal("last4")) ? null : reader.GetString(reader.GetOrdinal("last4")),
            PaypalTxId = reader.IsDBNull(reader.GetOrdinal("paypal_tx_id")) ? null : reader.GetString(reader.GetOrdinal("paypal_tx_id")),
            Reference = reader.IsDBNull(reader.GetOrdinal("reference")) ? null : reader.GetString(reader.GetOrdinal("reference")),
            GiftCard = reader.IsDBNull(reader.GetOrdinal("gift_card")) ? null : reader.GetString(reader.GetOrdinal("gift_card")),
        };
    }

    public List<Transaction> GetByDateRange(DateTime from, DateTime to)
    {
        var list = new List<Transaction>();
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            SELECT t.*, c.first_name, c.last_name, c.email
            FROM transactions t
            LEFT JOIN customers c ON c.id = t.customer_id
            WHERE t.date BETWEEN @from AND @to
            ORDER BY t.date", conn);
        cmd.Parameters.AddWithValue("from", from);
        cmd.Parameters.AddWithValue("to", to);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapWithCustomer(reader));
        return list;
    }

    private static Transaction MapWithCustomer(NpgsqlDataReader r)
    {
        var t = new Transaction
        {
            Id = r.GetInt32(r.GetOrdinal("id")),
            RecordId = r.GetInt32(r.GetOrdinal("record_id")),
            Date = r.GetDateTime(r.GetOrdinal("date")),
            Amount = r.GetDecimal(r.GetOrdinal("amount")),
            Currency = r.GetString(r.GetOrdinal("currency")),
            CustomerId = r.GetInt32(r.GetOrdinal("customer_id")),
            Notes = r.IsDBNull(r.GetOrdinal("notes")) ? null : r.GetString(r.GetOrdinal("notes")),
        };

        try
        {
            t.Customer = new Customer
            {
                FirstName = r.GetString(r.GetOrdinal("first_name")),
                LastName = r.GetString(r.GetOrdinal("last_name")),
                Email = r.GetString(r.GetOrdinal("email")),
            };
        }
        catch { }

        return t;
    }
}
