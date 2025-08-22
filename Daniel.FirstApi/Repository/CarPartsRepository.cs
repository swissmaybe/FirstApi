using System.Data;
using Daniel.FirstApi;
using Npgsql;

namespace ConsoleApp5;

public class CarPartsRepository
{
    #region Public Methods

    public void Get()
    {
        CarParts carParts = null; 
        string sql = """
                     SELECT CarId, PartId, Quantity
                     FROM  CarParts
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            carParts = new CarParts();
            {
                carParts.CarId = (Guid)dataReader["CarId"];
                carParts.PartId = (Guid)dataReader["PartId"];
                carParts.Quantity = (int)dataReader["Quantity"];
            }
            
            Console.WriteLine($"CarId: {carParts.CarId}, PartId: {carParts.PartId},  Quantity: {carParts.Quantity}");
        }
    }
    
    public CarParts GetSingle(Guid carId, Guid partId) 
    {
        CarParts carParts = null; 
        string sql = """
                     SELECT CarId, PartId, Quantity
                     FROM  CarParts
                     WHERE CarId = @CarId AND PartId = @PartId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@CarId", carId);
        command.Parameters.AddWithValue("@PartId", partId);
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        if (dataReader.Read())
        {
            carParts = new CarParts()
            {
               CarId = (Guid)dataReader["CarId"],
               PartId = (Guid)dataReader["PartId"],
               Quantity = (int)dataReader["Quantity"]
            };
        }
        
        return carParts;
    }
    
    public void Insert(CarParts carParts)
    {
        string sql = """
                     INSERT INTO CarParts (CarId, PartId, Quantity)
                     VALUES (@CarId, @PartId, @Quantity)
                     """; 
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(carParts, command);

        connection.Open();
        command.ExecuteNonQuery();
    }
    
    public void Update(CarParts carParts)
    {
        string sql = """
                     UPDATE CarParts SET 
                      Quantity = @Quantity
                     WHERE CarId = @CarId AND PartId = @PartId
                     """;
        
        using var connection = new NpgsqlConnection("Host=localhost;Database=newcarbase;Username=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        
        GetParameters(carParts, command);

        
        connection.Open();
        command.ExecuteNonQuery();
    }
    
    public void Delete(Guid carId, Guid partId)
    {
        string sql = """
                     DELETE FROM CarParts 
                     WHERE carId = @CarId AND partId = @PartId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@CarId", carId);
        command.Parameters.AddWithValue("@PartId", partId);
        connection.Open();
        command.ExecuteNonQuery();
    }
    
    
    #endregion Public Methods
    
    #region Private Methods
    private static void GetParameters(CarParts carParts, NpgsqlCommand command)
    {
        command.Parameters.AddWithValue("@CarId", carParts.CarId);
        command.Parameters.AddWithValue("@PartId", carParts.PartId);
        command.Parameters.AddWithValue("@Quantity", carParts.Quantity);
    }
    
    #endregion Private Methods
}