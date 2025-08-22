using System.Data;
using Daniel.FirstApi;
using Npgsql;

namespace ConsoleApp5;

public class ModelRepository
{
    #region Public Methods
    
    public void Get()
    {
        Model model = null;
        string sql = """
                     SELECT mo.ModelId, mo.ManufacturerId, mo.ModelName, ma.ManufacturerName
                     FROM Model mo
                     JOIN Manufacturer ma ON mo.ManufacturerId = ma.ManufacturerId
                     """;
        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();

        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            model = new Model();
            {
                model.ModelId = (Guid)dataReader["ModelId"];
                model.ManufacturerId = (Guid)dataReader["ManufacturerId"];
                model.ModelName = (string)dataReader["ModelName"];
            }

            Console.WriteLine($"Model: {model.ModelId}, {model.ManufacturerId}, {model.ModelName}");
        }
    }

    public Model GetSingle(Guid ModelId)
    {
        Model model = null;
        string sql = """
                     SELECT mo.ModelId, mo.ManufacturerId, mo.ModelName, ma.ManufacturerName
                     FROM Model mo
                     JOIN Manufacturer ma ON mo.ManufacturerId = ma.ManufacturerId
                     WHERE ModelId = @ModelId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@ModelId", ModelId);
        connection.Open();

        using var dataReader = command.ExecuteReader();
        if (dataReader.Read())
        {
            model = new Model()
            {
                ModelId = (Guid)dataReader["ModelId"],
                ManufacturerId = (Guid)dataReader["ManufacturerId"],
                ModelName = (string)dataReader["ModelName"]
            };
        }
        
        return model;
    }

    public void Insert(Model model)
    {
        string sql = """
                     INSERT INTO Model (ModelId, ManufacturerId, ModelName) 
                     VALUES (@ModelId, @ManufacturerId, @ModelName)
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(model, command);

        connection.Open();
        command.ExecuteNonQuery(); 
    }

    public void Update(Model model)
    {
        string sql = """
                     UPDATE Model SET 
                      ManufacturerId = @ManufacturerId,
                      ModelName = @ModelName
                     WHERE ModelId = @ModelId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost;Database=newcarbase;Username=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(model, command);

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(Guid ModelId)
    {
        string sql = """
                     DELETE FROM Model WHERE ModelId = @ModelId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@ModelId", ModelId);
        connection.Open();
        command.ExecuteNonQuery();
    }
    
    #endregion 

    
    #region Private Methods
    private static void GetParameters(Model model, NpgsqlCommand command)
    {
        command.Parameters.AddWithValue("@ModelId", model.ModelId);
        command.Parameters.AddWithValue("@ManufacturerId", model.ManufacturerId);
        command.Parameters.AddWithValue("@ModelName", model.ModelName);
    }
    
    #endregion
}