using System.Data;
using Daniel.FirstApi;
using Npgsql;

namespace ConsoleApp5;

public class SaleRepository
{
    #region Public Methods
    
    public void Get()
    {
        Sale sale = null;
        string sql = """
                     SELECT SaleId, CarId, CustomerId, SaleDate, SalePrice
                     FROM Sale
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            sale = new Sale();
            {
                sale.SaleId = (Guid)dataReader["SaleId"];
                sale.CarId = (Guid)dataReader["CarId"];
                sale.CustomerId = (Guid)dataReader["CustomerId"];
                sale.SaleDate = (DateTime)dataReader["SaleDate"];
                sale.SalePrice = (decimal)dataReader["SalePrice"];
                
            }
            
            Console.WriteLine($"SaleId: {sale.SaleId},  CarId: {sale.CarId}, CustomerId: {sale.CustomerId}, SaleDate: {sale.SaleDate}, SalePrice: {sale.SalePrice}");
        }
        
        
    }
    
    public Sale GetSingle(Guid saleId)
    {
        Sale sale = null; 
        var sql = """
                  SELECT SaleId, CarId, CustomerId, SaleDate, SalePrice
                  FROM Sale
                  WHERE SaleId = @SaleId
                  """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        
        command.CommandType = CommandType.Text; 
        command.Parameters.AddWithValue("@SaleId", saleId);
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        if (dataReader.Read())
        {
            sale = new Sale()
            {
               SaleId = (Guid)dataReader["SaleId"],
               CarId = (Guid)dataReader["CarId"],
               CustomerId = (Guid)dataReader["CustomerId"],
               SaleDate = (DateTime)dataReader["SaleDate"],
               SalePrice = (decimal)dataReader["SalePrice"]
            }; 

        }
        return sale;
    }
    
    public void Insert(Sale sale)
    {
        string sql = """
                     INSERT INTO Sale (SaleId, CarId, CustomerId, SaleDate, SalePrice) 
                     VALUES (@SaleId, @CarId, @CustomerId, @SaleDate, @SalePrice)
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(sale, command);

        connection.Open();
        command.ExecuteNonQuery(); 
    }

    public void Update(Sale sale)
    {
        string sql = """
                     UPDATE Sale SET 
                      CarId = @CarId,
                      CustomerId = @CustomerId,
                      SaleDate = @SaleDate,
                      SalePrice = @SalePrice
                     WHERE SaleId = @SaleId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost;Database=newcarbase;Username=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(sale, command);

        connection.Open();
        command.ExecuteNonQuery();
    }
    
    public void Delete(Guid saleId)
    {
        string sql = """
                     DELETE FROM Sale WHERE SaleId = @SaleId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@SaleId", saleId);
        connection.Open();
        command.ExecuteNonQuery();
    }
    
    #endregion Public Methods
    
    
    #region Private Methods
    private static void GetParameters(Sale sale, NpgsqlCommand command)
    {
        command.Parameters.AddWithValue("@SaleId", sale.SaleId);
        command.Parameters.AddWithValue("@CarId", sale.CarId);
        command.Parameters.AddWithValue("@CustomerId", sale.CustomerId);
        command.Parameters.AddWithValue("@SaleDate", sale.SaleDate);
        command.Parameters.AddWithValue("@SalePrice", sale.SalePrice);
    }
    
    #endregion Private Methods
}