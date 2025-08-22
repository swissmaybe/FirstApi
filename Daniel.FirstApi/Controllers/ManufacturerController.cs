using System.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Daniel.FirstApi.Controllers;

[ApiController]
public class ManufacturerController : ControllerBase
{
    [HttpGet]
    [Route("api/manufacturers")]
    public ActionResult<List<Manufacturer>> Get()
    {
        var manufacturers = new List<Manufacturer>();
        string sql = """
                     SELECT ManufacturerId, ManufacturerName
                     FROM Manufacturer
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();

        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            manufacturers.Add(new Manufacturer()
            {
                ManufacturerId = (Guid)dataReader["ManufacturerId"],
                ManufacturerName = (string)dataReader["ManufacturerName"]
            });
        }

        return Ok(manufacturers);
    }

    [HttpGet]
    [Route("api/manufacturers/{manufacturerId:guid}")]
    public ActionResult<Manufacturer> GetSingle(Guid manufacturerId)
    {
        Manufacturer manufacturer = null;

        string sql = """
                     SELECT ManufacturerId, ManufacturerName
                     FROM Manufacturer
                     WHERE ManufacturerId = @ManufacturerId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@ManufacturerId", manufacturerId);

        connection.Open();
        using var dataReader = command.ExecuteReader();

        if (dataReader.Read())
        {
            manufacturer = new Manufacturer()
            {
                ManufacturerId = (Guid)dataReader["ManufacturerId"],
                ManufacturerName = (string)dataReader["ManufacturerName"]
            };
        }

        if (manufacturer == null)
        {
            return NotFound();
        }

        return Ok(manufacturer);
    }

    [HttpPost]
    [Route("api/manufacturers")]
    public ActionResult<Manufacturer> Create([FromBody] Manufacturer manufacturer)
    {
        string sql = """
                     INSERT INTO Manufacturer (ManufacturerId, ManufacturerName)
                     VALUES (@ManufacturerId, @ManufacturerName)
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ManufacturerId", manufacturer.ManufacturerId);
        command.Parameters.AddWithValue("@ManufacturerName", manufacturer.ManufacturerName);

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
    [Route("api/manufacturers/{manufacturerId:guid}")]
    public IActionResult Update(Guid manufacturerId, [FromBody] Manufacturer manufacturer)
    {
        string sql = """
                     UPDATE Manufacturer SET
                     ManufacturerName = @ManufacturerName
                     WHERE ManufacturerId = @ManufacturerId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ManufacturerId", manufacturerId);
        command.Parameters.AddWithValue("@ManufacturerName", manufacturer.ManufacturerName);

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
    [Route("api/manufacturers/{manufacturerId:guid}")]
    public IActionResult Delete(Guid manufacturerId)
    {
        string sql = """
                     DELETE FROM Manufacturer WHERE ManufacturerId = @ManufacturerId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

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
