using System.Data;
using Microsoft.Data.SqlClient;
using Lab08.Models;

namespace Lab08.Data;

public interface IProductRepository
{
    List<Product> GetAll();
    Product? GetById(int id);
    void Insert(Product product);
    bool Update(Product product);
    bool Delete(int id);
}

public class ProductRepository(IConfiguration configuration) : IProductRepository
{
    private readonly string connectionString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Missing connection string.");

    public List<Product> GetAll()
    {
        var products = new List<Product>();
        using var con = new SqlConnection(connectionString);
        using var cmd = new SqlCommand("SELECT Id, Name, Price, Description, ImagePath FROM dbo.Products ORDER BY Id DESC", con);
        con.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) products.Add(ReadProduct(reader));
        return products;
    }

    public Product? GetById(int id)
    {
        using var con = new SqlConnection(connectionString);
        using var cmd = new SqlCommand("SELECT Id, Name, Price, Description, ImagePath FROM dbo.Products WHERE Id=@Id", con);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        con.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadProduct(reader) : null;
    }

    public void Insert(Product product)
    {
        using var con = new SqlConnection(connectionString);
        using var cmd = new SqlCommand(
            "INSERT INTO dbo.Products (Name, Price, Description, ImagePath) VALUES (@Name, @Price, @Description, @ImagePath)", con);
        AddParameters(cmd, product);
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public bool Update(Product product)
    {
        using var con = new SqlConnection(connectionString);
        using var cmd = new SqlCommand(
            "UPDATE dbo.Products SET Name=@Name, Price=@Price, Description=@Description, ImagePath=@ImagePath WHERE Id=@Id", con);
        AddParameters(cmd, product);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = product.Id;
        con.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var con = new SqlConnection(connectionString);
        using var cmd = new SqlCommand("DELETE FROM dbo.Products WHERE Id=@Id", con);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        con.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    private static Product ReadProduct(SqlDataReader reader) => new Product
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Price = reader.GetDecimal(2),
        Description = reader.IsDBNull(3) ? null : reader.GetString(3),
        ImagePath = reader.IsDBNull(4) ? null : reader.GetString(4)
    };

    private static void AddParameters(SqlCommand cmd, Product product)
    {
        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = product.Name.Trim();
        var price = cmd.Parameters.Add("@Price", SqlDbType.Decimal);
        price.Precision = 18; price.Scale = 2; price.Value = product.Price;
        cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 300).Value =
            (object?)product.Description ?? DBNull.Value;
        cmd.Parameters.Add("@ImagePath", SqlDbType.NVarChar, 260).Value =
            (object?)product.ImagePath ?? DBNull.Value;
    }
}
