using System.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Daniel.FirstApi.Controllers;

[ApiController]
public class PartManufacturerController : ControllerBase
{
    [HttpGet]
    [Route("api/partmanufacturers")]
    public ActionResult<List<PartManufacturer>> Get()
    {
        var partManufacturers = new List<PartManufacturer>();
        string sql = """
                     SELECT PartId, ManufacturerId, SKU
                     FROM PartManufacturer
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();

        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            partManufacturers.Add(new PartManufacturer()
            {
                PartId = (Guid)dataReader["PartId"],
                ManufacturerId = (Guid)dataReader["ManufacturerId"],
                SKU = (string)dataReader["SKU"]
            });
        }

        return Ok(partManufacturers);
    }

    [HttpGet]
    [Route("api/partmanufacturers/{partId:guid}/{manufacturerId:guid}")]
    public ActionResult<PartManufacturer> GetSingle(Guid partId, Guid manufacturerId)
    {
        PartManufacturer partManufacturer = null;

        string sql = """
                     SELECT PartId, ManufacturerId, SKU
                     FROM PartManufacturer
                     WHERE PartId = @PartId AND ManufacturerId = @ManufacturerId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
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

        if (partManufacturer == null)
        {
            return NotFound();
        }

        return Ok(partManufacturer);
    }

    [HttpPost]
    [Route("api/partmanufacturers")]
    public ActionResult<PartManufacturer> Create([FromBody] PartManufacturer partManufacturer)
    {
        string sql = """
                     INSERT INTO PartManufacturer (PartId, ManufacturerId, SKU)
                     VALUES (@PartId, @ManufacturerId, @SKU)
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@PartId", partManufacturer.PartId);
        command.Parameters.AddWithValue("@ManufacturerId", partManufacturer.ManufacturerId);
        command.Parameters.AddWithValue("@SKU", partManufacturer.SKU);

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
    [Route("api/partmanufacturers/{partId:guid}/{manufacturerId:guid}")]
    public IActionResult Update(Guid partId, Guid manufacturerId, [FromBody] PartManufacturer partManufacturer)
    {
        string sql = """
                     UPDATE PartManufacturer SET
                     SKU = @SKU
                     WHERE PartId = @PartId AND ManufacturerId = @ManufacturerId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@PartId", partId);
        command.Parameters.AddWithValue("@ManufacturerId", manufacturerId);
        command.Parameters.AddWithValue("@SKU", partManufacturer.SKU);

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
    [Route("api/partmanufacturers/{partId:guid}/{manufacturerId:guid}")]
    public IActionResult Delete(Guid partId, Guid manufacturerId)
    {
        string sql = """
                     DELETE FROM PartManufacturer
                     WHERE PartId = @PartId AND ManufacturerId = @ManufacturerId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@PartId", partId);
        command.Parameters.AddWithValue("@ManufacturerId", manufacturerId);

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
