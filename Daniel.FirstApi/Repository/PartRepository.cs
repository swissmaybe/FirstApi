using System.Data;
using Daniel.FirstApi;
using Npgsql;

namespace ConsoleApp5;

public class PartRepository
{
    public void Get()
    {
        Part part = null;
        string sql = """
                     SELECT PartId, PartName
                     From Part
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            part = new Part();
            {
                part.PartId = (Guid)dataReader["PartId"];
                part.PartName = (string)dataReader["PartName"];
            }
            
            Console.WriteLine($"PartId: {part.PartId}, PartName: {part.PartName}");
        }
        
    }

    public Part GetSingle(Guid partId)
    {
        Part part = null;
        string sql = """
                     SELECT PartId, PartName
                     From Part
                     WHERE PartId = @PartId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text; 
        command.Parameters.AddWithValue("@PartId", partId);
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        if (dataReader.Read())
        {
            part = new Part();
            {
                part.PartId = (Guid)dataReader["PartId"];
                part.PartName = (string)dataReader["PartName"];
            }
        }
        
        return part;
    }

    public void Insert(Part part)
    {
        string sql = """
                     INSERT INTO Part (PartId, PartName)
                     VALUES (@PartId, @PartName)
                     """; 
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@PartId", part.PartId);
        command.Parameters.AddWithValue("@PartName", part.PartName);
        
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Update(Part part)
    {
        string sql = """
                     UPDATE Part SET
                     PartName = @PartName
                     Where PartId = @PartId
                     """;
        
        using var connection = new NpgsqlConnection("Host=localhost;Database=newcarbase;Username=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        
        command.Parameters.AddWithValue("@PartId", part.PartId);
        command.Parameters.AddWithValue("@PartName", part.PartName);
        
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(Guid partId)
    {
        string sql = """
                     DELETE FROM Part WHERE PartId = @PartId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@PartId", partId);
        connection.Open();
        command.ExecuteNonQuery();
    }
}