using System.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Daniel.FirstApi.Controllers;

[ApiController]
public class ServiceCenterController : ControllerBase
{
    [HttpGet]
    [Route("api/servicecenters")]
    public ActionResult<List<ServiceCenter>> Get()
    {
        var serviceCenters = new List<ServiceCenter>();
        string sql = """
                     SELECT ServiceCenterId, CenterName, Location
                     FROM ServiceCenter
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();

        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            serviceCenters.Add(new ServiceCenter()
            {
                ServiceCenterId = (Guid)dataReader["ServiceCenterId"],
                CenterName = (string)dataReader["CenterName"],
                Location = (string)dataReader["Location"]
            });
        }

        return Ok(serviceCenters);
    }

    [HttpGet]
    [Route("api/servicecenters/{serviceCenterId:guid}")]
    public ActionResult<ServiceCenter> GetSingle(Guid serviceCenterId)
    {
        ServiceCenter serviceCenter = null;

        string sql = """
                     SELECT ServiceCenterId, CenterName, Location
                     FROM ServiceCenter
                     WHERE ServiceCenterId = @ServiceCenterId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@ServiceCenterId", serviceCenterId);

        connection.Open();
        using var dataReader = command.ExecuteReader();

        if (dataReader.Read())
        {
            serviceCenter = new ServiceCenter()
            {
                ServiceCenterId = (Guid)dataReader["ServiceCenterId"],
                CenterName = (string)dataReader["CenterName"],
                Location = (string)dataReader["Location"]
            };
        }

        if (serviceCenter == null)
        {
            return NotFound();
        }

        return Ok(serviceCenter);
    }

    [HttpPost]
    [Route("api/servicecenters")]
    public ActionResult<ServiceCenter> Create([FromBody] ServiceCenter serviceCenter)
    {
        string sql = """
                     INSERT INTO ServiceCenter (ServiceCenterId, CenterName, Location)
                     VALUES (@ServiceCenterId, @CenterName, @Location)
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ServiceCenterId", serviceCenter.ServiceCenterId);
        command.Parameters.AddWithValue("@CenterName", serviceCenter.CenterName);
        command.Parameters.AddWithValue("@Location", serviceCenter.Location);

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
    [Route("api/servicecenters/{serviceCenterId:guid}")]
    public IActionResult Update(Guid serviceCenterId, [FromBody] ServiceCenter serviceCenter)
    {
        string sql = """
                     UPDATE ServiceCenter SET
                     CenterName = @CenterName,
                     Location = @Location
                     WHERE ServiceCenterId = @ServiceCenterId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ServiceCenterId", serviceCenterId);
        command.Parameters.AddWithValue("@CenterName", serviceCenter.CenterName);
        command.Parameters.AddWithValue("@Location", serviceCenter.Location);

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
    [Route("api/servicecenters/{serviceCenterId:guid}")]
    public IActionResult Delete(Guid serviceCenterId)
    {
        string sql = """
                     DELETE FROM ServiceCenter WHERE ServiceCenterId = @ServiceCenterId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ServiceCenterId", serviceCenterId);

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
