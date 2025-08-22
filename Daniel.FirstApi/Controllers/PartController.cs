using Daniel.FirstApi;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace ConsoleApp5;

[ApiController]
public class PartController : ControllerBase
{
    [HttpGet]
    [Route("api/parts")]
    public ActionResult<List<Part>> Get()
    {
        List<Part> parts = new List<Part>();

        string sql = """
                     SELECT PartId, PartName
                     FROM Part
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        connection.Open();

        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            Part part = new Part()
            {
                PartId = (Guid)dataReader["PartId"],
                PartName = (string)dataReader["PartName"]
            };

            parts.Add(part);
        }

        return parts;
    }

    [HttpGet]
    [Route("api/parts/{partId:guid}")]
    public ActionResult<Part> GetSingle(Guid partId)
    {
        Part part = null;

        string sql = """
                     SELECT PartId, PartName
                     FROM Part
                     WHERE PartId = @PartId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PartId", partId);
        connection.Open();

        using var dataReader = command.ExecuteReader();
        if (dataReader.Read())
        {
            part = new Part()
            {
                PartId = (Guid)dataReader["PartId"],
                PartName = (string)dataReader["PartName"]
            };
        }

        if (part == null)
        {
            return this.StatusCode(404);
        }

        return part;
    }

    [HttpPost]
    [Route("api/parts")]
    public ActionResult Create(Part part)
    {
        string sql = """
                     INSERT INTO Part (PartId, PartName)
                     VALUES (@PartId, @PartName)
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PartId", part.PartId);
        command.Parameters.AddWithValue("@PartName", part.PartName);

        connection.Open();
        var result = command.ExecuteNonQuery();

        if (result == 1)
        {
            return this.StatusCode(201);
        }
        else
        {
            return this.StatusCode(500);
        }
    }

    [HttpPut]
    [Route("api/parts/{partId:guid}")]
    public ActionResult Update(Guid partId, [FromBody] Part part)
    {
        string sql = """
                     UPDATE Part SET
                      PartName = @PartName
                     WHERE PartId = @PartId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PartId", partId);
        command.Parameters.AddWithValue("@PartName", part.PartName);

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
    [Route("api/parts/{partId:guid}")]
    public ActionResult Delete(Guid partId)
    {
        string sql = """
                     DELETE FROM Part WHERE PartId = @PartId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PartId", partId);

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
