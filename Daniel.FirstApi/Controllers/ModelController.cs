using System.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Daniel.FirstApi.Controllers;

[ApiController]
public class ModelController : ControllerBase
{
    [HttpGet]
    [Route("api/models")]
    public ActionResult<List<Model>> Get()
    {
        var models = new List<Model>();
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
            models.Add(new Model()
            {
                ModelId = (Guid)dataReader["ModelId"],
                ManufacturerId = (Guid)dataReader["ManufacturerId"],
                ModelName = (string)dataReader["ModelName"]
            });
        }

        return Ok(models);
    }

    [HttpGet]
    [Route("api/models/{modelId:guid}")]
    public ActionResult<Model> GetSingle(Guid modelId)
    {
        Model model = null;

        string sql = """
                     SELECT mo.ModelId, mo.ManufacturerId, mo.ModelName, ma.ManufacturerName
                     FROM Model mo
                     JOIN Manufacturer ma ON mo.ManufacturerId = ma.ManufacturerId
                     WHERE mo.ModelId = @ModelId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@ModelId", modelId);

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

        if (model == null)
        {
            return NotFound();
        }

        return Ok(model);
    }

    [HttpPost]
    [Route("api/models")]
    public ActionResult<Model> Create([FromBody] Model model)
    {
        string sql = """
                     INSERT INTO Model (ModelId, ManufacturerId, ModelName)
                     VALUES (@ModelId, @ManufacturerId, @ModelName)
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ModelId", model.ModelId);
        command.Parameters.AddWithValue("@ManufacturerId", model.ManufacturerId);
        command.Parameters.AddWithValue("@ModelName", model.ModelName);

        connection.Open();
        var result = command.ExecuteNonQuery();

        if (result == 1)
        {
            return this.StatusCode(201);
        }
        else
        {
            return this.StatusCode(400);
        }
    }

    [HttpPut]
    [Route("api/models/{modelId:guid}")]
    public IActionResult Update(Guid modelId, [FromBody] Model model)
    {
        string sql = """
                     UPDATE Model SET 
                         ManufacturerId = @ManufacturerId,
                         ModelName = @ModelName
                     WHERE ModelId = @ModelId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ModelId", modelId);
        command.Parameters.AddWithValue("@ManufacturerId", model.ManufacturerId);
        command.Parameters.AddWithValue("@ModelName", model.ModelName);

        connection.Open();
        var result = command.ExecuteNonQuery();

        if (result == 1)
        {
            return this.StatusCode(204);
        }
        else
        {
            return this.StatusCode(404);
        }
    }

    [HttpDelete]
    [Route("api/models/{modelId:guid}")]
    public IActionResult Delete(Guid modelId)
    {
        string sql = """
                     DELETE FROM Model WHERE ModelId = @ModelId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@ModelId", modelId);

        connection.Open();
        var result = command.ExecuteNonQuery();

        if (result == 1)
        {
            return this.StatusCode(204);
        }
        else
        {
            return this.StatusCode(404);
        }
    }
}
