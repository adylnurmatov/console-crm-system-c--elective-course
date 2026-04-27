using DataManager.Database;
using DataManager.Models;
using Npgsql;

namespace DataManager.Repositories;

public class CustomerRepository : IRepository<Customer>
{
    private readonly DbConnectionProvider _db;

    public CustomerRepository(DbConnectionProvider db) => _db = db;

    public List<Customer> GetAll()
    {
        var list = new List<Customer>();
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand("SELECT * FROM customers ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public T? GetById<T>(int id) where T : class => GetById(id) as T;

    public Customer? GetById(int id)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand("SELECT * FROM customers WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public int Add(Customer entity)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            INSERT INTO customers (first_name, last_name, email, street, city, postal_code, country)
            VALUES (@fn, @ln, @email, @street, @city, @zip, @country)
            RETURNING id", conn);
        AddParams(cmd, entity);
        return (int)cmd.ExecuteScalar()!;
    }

    public bool Update(Customer entity)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            UPDATE customers SET first_name=@fn, last_name=@ln, email=@email,
            street=@street, city=@city, postal_code=@zip, country=@country
            WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", entity.Id);
        AddParams(cmd, entity);
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand("DELETE FROM customers WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<Customer> Search(string query)
    {
        var list = new List<Customer>();
        using var conn = _db.CreateConnection();
        using var cmd = new NpgsqlCommand(@"
            SELECT * FROM customers
            WHERE first_name ILIKE @q OR last_name ILIKE @q OR email ILIKE @q OR city ILIKE @q
            ORDER BY id", conn);
        cmd.Parameters.AddWithValue("q", $"%{query}%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    private static void AddParams(NpgsqlCommand cmd, Customer c)
    {
        cmd.Parameters.AddWithValue("fn", c.FirstName);
        cmd.Parameters.AddWithValue("ln", c.LastName);
        cmd.Parameters.AddWithValue("email", c.Email);
        cmd.Parameters.AddWithValue("street", (object?)c.Street ?? DBNull.Value);
        cmd.Parameters.AddWithValue("city", (object?)c.City ?? DBNull.Value);
        cmd.Parameters.AddWithValue("zip", (object?)c.PostalCode ?? DBNull.Value);
        cmd.Parameters.AddWithValue("country", (object?)c.Country ?? DBNull.Value);
    }

    private static Customer Map(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("id")),
        FirstName = r.GetString(r.GetOrdinal("first_name")),
        LastName = r.GetString(r.GetOrdinal("last_name")),
        Email = r.GetString(r.GetOrdinal("email")),
        Street = r.IsDBNull(r.GetOrdinal("street")) ? null : r.GetString(r.GetOrdinal("street")),
        City = r.IsDBNull(r.GetOrdinal("city")) ? null : r.GetString(r.GetOrdinal("city")),
        PostalCode = r.IsDBNull(r.GetOrdinal("postal_code")) ? null : r.GetString(r.GetOrdinal("postal_code")),
        Country = r.IsDBNull(r.GetOrdinal("country")) ? null : r.GetString(r.GetOrdinal("country")),
    };
}
