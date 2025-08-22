using System.Data;
using Daniel.FirstApi;
using Npgsql;

namespace ConsoleApp5;

public class PartManufacturerRepository
{
    
    #region Public Methods
    
    public void Get()
    {
        PartManufacturer partManufacturer = null;
        string sql = """
                     SELECT PartId, ManufacturerId, SKU
                     From PartManufacturer
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text; 
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            partManufacturer = new PartManufacturer();
            {
                partManufacturer.PartId = (Guid)dataReader["PartId"];
                partManufacturer.ManufacturerId = (Guid)dataReader["ManufacturerId"];
                partManufacturer.SKU = (string)dataReader["SKU"];
            }
            
            Console.WriteLine($"PartId: {partManufacturer.PartId}, ManufacturerId: {partManufacturer.ManufacturerId}, SKU: {partManufacturer.SKU}");
        }
        
    }
    
    public PartManufacturer GetSingle(Guid partId, Guid manufacturerId)
    {
        PartManufacturer partManufacturer = null;
        string sql = """
                     SELECT PartId, ManufacturerId, SKU
                     From PartManufacturer
                     WHERE PartId = @PartId AND ManufacturerId = @ManufacturerId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        
        command.CommandType = CommandType.Text; 
        command.Parameters.AddWithValue("@PartId", partId);
        command.Parameters.AddWithValue("@ManufacturerId", manufacturerId);
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        if (dataReader.Read())
        {
            partManufacturer = new PartManufacturer()
            {
                PartId = (Guid)dataReader["PartId"],
                ManufacturerId = (Guid)dataReader["ManufacturerId"],
                SKU = (string)dataReader["SKU"]
            };
        }
        
        return partManufacturer;
    }
    
    public void Insert(PartManufacturer partManufacturer)
    {
        string sql = """
                     INSERT INTO PartManufacturer (PartId, ManufacturerId, SKU)
                     VALUES (@PartId, @ManufacturerId, @SKU)
                     """; 
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(partManufacturer, command);

        connection.Open();
        command.ExecuteNonQuery();
    }
    
    public void Update(PartManufacturer partManufacturer)
    {
        string sql = """
                     UPDATE PartManufacturer SET
                     SKU = @SKU
                     Where PartId = @PartID AND ManufacturerId = @ManufacturerId
                     """;
        
        using var connection = new NpgsqlConnection("Host=localhost;Database=newcarbase;Username=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        
        GetParameters(partManufacturer, command);

        
        connection.Open();
        command.ExecuteNonQuery();
    }
    
    public void Delete(Guid partId, Guid manufacturerId)
    {
        string sql = """
                     DELETE FROM PartManufacturer 
                     WHERE partId = @PartId AND manufacturerId = @ManufacturerId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@PartId", partId);
        command.Parameters.AddWithValue("@ManufacturerId", manufacturerId);
        connection.Open();
        command.ExecuteNonQuery();
    }
    
    #endregion Public Methods
    
    
    #region Private Methods
    private static void GetParameters(PartManufacturer partManufacturer, NpgsqlCommand command)
    {
        command.Parameters.AddWithValue("@PartId", partManufacturer.PartId);
        command.Parameters.AddWithValue("@ManufacturerId", partManufacturer.ManufacturerId);
        command.Parameters.AddWithValue("@SKU", partManufacturer.SKU);
    }

    #endregion Private Methods
}