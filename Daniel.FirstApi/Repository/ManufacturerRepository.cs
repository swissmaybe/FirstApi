using System.Data;
using Daniel.FirstApi;
using Npgsql;

namespace ConsoleApp5;

public class ManufacturerRepository
{
    public void Get()
    {
        Manufacturer manufacturer = null;
        string sql = """
                     SELECT ManufacturerId, ManufacturerName
                     From Manufacturer
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text; 
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            manufacturer = new Manufacturer();
            {
                manufacturer.ManufacturerId = (Guid)dataReader["ManufacturerId"];
                manufacturer.ManufacturerName = (string)dataReader["ManufacturerName"];
            }
            
            Console.WriteLine($"ManufacturerId: {manufacturer.ManufacturerId},  ManufacturerName: {manufacturer.ManufacturerName}");
        }
        
    }

    public Manufacturer GetSingle(Guid manufacturerId)
    {
        Manufacturer manufacturer = null;
        string sql = """
                     SELECT ManufacturerId, ManufacturerName
                     From Manufacturer
                     WHERE ManufacturerId = @ManufacturerId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text; 
        command.Parameters.AddWithValue("@ManufacturerId", manufacturerId);
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        if (dataReader.Read())
        {
            manufacturer = new Manufacturer();
            {
                manufacturer.ManufacturerId = (Guid)dataReader["ManufacturerId"];
                manufacturer.ManufacturerName = (string)dataReader["ManufacturerName"];
            }
        }
        
        return manufacturer;
    }

    public void Insert(Manufacturer manufacturer)
    {
        string sql = """
                     INSERT INTO Manufacturer (ManufacturerId, ManufacturerName)
                     VALUES (@ManufacturerId, @ManufacturerName)
                     """; 
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ManufacturerId", manufacturer.ManufacturerId);
        command.Parameters.AddWithValue("@ManufacturerName", manufacturer.ManufacturerName);
        
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Update(Manufacturer manufacturer)
    {
        string sql = """
                     UPDATE Manufacturer SET
                     ManufacturerName = @ManufacturerName
                     Where ManufacturerId = @ManufacturerId
                     """;
        
        using var connection = new NpgsqlConnection("Host=localhost;Database=newcarbase;Username=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        
        command.Parameters.AddWithValue("@ManufacturerId", manufacturer.ManufacturerId);
        command.Parameters.AddWithValue("@ManufacturerName", manufacturer.ManufacturerName);
        
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(Guid manufacturerId)
    {
        string sql = """
                     DELETE FROM Manufacturer WHERE ManufacturerId = @ManufacturerId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@ManufacturerId", manufacturerId);
        connection.Open();
        command.ExecuteNonQuery();
    }
}