using DAL.Interfaces;
using Microsoft.Data.SqlClient;
using Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace DAL.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<int> CreateAsync(Product p)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        string query = "INSERT INTO Products (Name, Price) OUTPUT INSERTED.Id VALUES (@Name, @Price)";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Name", p.Name);
        command.Parameters.AddWithValue("@Price", p.Price);

        await connection.OpenAsync();
        return Convert.ToInt32(await command.ExecuteScalarAsync());

    }

    public async Task<bool> DeleteAsync(int id)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        string query = "DELETE FROM Products WHERE Id = @Id";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await connection.OpenAsync();
        int rowsAffected = await command.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<List<Product>> GetAllAsync(int pageNumber, int pageSize)
    {
        var products = new List<Product>();

        int offset = (pageNumber - 1) * pageSize;

        using var connection = new SqlConnection(_connectionString);
        string query = @"SELECT Id, Name, Price 
                        FROM Products
                        ORDER BY Id
                        OFFSET @offset ROWS
                        FETCH NEXT @pageSize ROWS ONLY;";


        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@offset", offset);
        command.Parameters.AddWithValue("@pageSize", pageSize);

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();
        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Price = reader.GetDecimal(2)
            });
        }

        return products;
    }

    public async Task<List<Product>> GetAllByNameAsync(string name)
    {
        List<Product> products = new List<Product>();

        using SqlConnection connection = new SqlConnection(_connectionString);
        string query = "SELECT Id, Name, Price FROM Products WHERE Name LIKE @Name ";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Name", "%" + name + "%");

        await connection.OpenAsync();

        using SqlDataReader reader = await command.ExecuteReaderAsync();

        while (reader.Read())
        {
            var product = new Product
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString() ?? "",
                Price = Convert.ToDecimal(reader["Price"])
            };

            products.Add(product);
        }

        return products;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        Product? product = null;

        using SqlConnection connection = new SqlConnection(_connectionString);
        string query = "SELECT Id, Name, Price FROM Products WHERE Id = @Id";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await connection.OpenAsync();

        using SqlDataReader reader = await command.ExecuteReaderAsync();

        if (reader.Read())
        {
            product = new Product
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString() ?? "",
                Price = Convert.ToDecimal(reader["Price"])
            };
        }

        return product;
    }

    public async Task<bool> UpdateAsync(Product p)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        string query = @"UPDATE Products 
                     SET Name = @Name, Price = @Price 
                     WHERE Id = @Id";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", p.Id);
        command.Parameters.AddWithValue("@Name", p.Name);
        command.Parameters.AddWithValue("@Price", p.Price);

        await connection.OpenAsync();
        int rowsAffected = await command.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

}
