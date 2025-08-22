using System.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Daniel.FirstApi.Controllers;

[ApiController]
public class ServiceRecordController : ControllerBase
{
    [HttpGet]
    [Route("api/servicerecords")]
    public ActionResult<List<ServiceRecord>> Get()
    {
        var serviceRecords = new List<ServiceRecord>();
        string sql = """
                     SELECT ServiceRecordId, CarId, ServiceCenterId, ServiceDate, Description
                     FROM ServiceRecord
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();

        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            serviceRecords.Add(new ServiceRecord()
            {
                ServiceRecordId = (Guid)dataReader["ServiceRecordId"],
                CarId = (Guid)dataReader["CarId"],
                ServiceCenterId = (Guid)dataReader["ServiceCenterId"],
                ServiceDate = (DateTime)dataReader["ServiceDate"],
                Description = (string)dataReader["Description"]
            });
        }

        return Ok(serviceRecords);
    }

    [HttpGet]
    [Route("api/servicerecords/{serviceRecordId:guid}")]
    public ActionResult<ServiceRecord> GetSingle(Guid serviceRecordId)
    {
        ServiceRecord serviceRecord = null;

        string sql = """
                     SELECT ServiceRecordId, CarId, ServiceCenterId, ServiceDate, Description
                     FROM ServiceRecord
                     WHERE ServiceRecordId = @ServiceRecordId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@ServiceRecordId", serviceRecordId);

        connection.Open();
        using var dataReader = command.ExecuteReader();

        if (dataReader.Read())
        {
            serviceRecord = new ServiceRecord()
            {
                ServiceRecordId = (Guid)dataReader["ServiceRecordId"],
                CarId = (Guid)dataReader["CarId"],
                ServiceCenterId = (Guid)dataReader["ServiceCenterId"],
                ServiceDate = (DateTime)dataReader["ServiceDate"],
                Description = (string)dataReader["Description"]
            };
        }

        if (serviceRecord == null)
        {
            return NotFound();
        }

        return Ok(serviceRecord);
    }

    [HttpPost]
    [Route("api/servicerecords")]
    public ActionResult<ServiceRecord> Create([FromBody] ServiceRecord serviceRecord)
    {
        string sql = """
                     INSERT INTO ServiceRecord (ServiceRecordId, CarId, ServiceCenterId, ServiceDate, Description)
                     VALUES (@ServiceRecordId, @CarId, @ServiceCenterId, @ServiceDate, @Description)
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ServiceRecordId", serviceRecord.ServiceRecordId);
        command.Parameters.AddWithValue("@CarId", serviceRecord.CarId);
        command.Parameters.AddWithValue("@ServiceCenterId", serviceRecord.ServiceCenterId);
        command.Parameters.AddWithValue("@ServiceDate", serviceRecord.ServiceDate);
        command.Parameters.AddWithValue("@Description", serviceRecord.Description);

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
    [Route("api/servicerecords/{serviceRecordId:guid}")]
    public IActionResult Update(Guid serviceRecordId, [FromBody] ServiceRecord serviceRecord)
    {
        string sql = """
                     UPDATE ServiceRecord SET
                     CarId = @CarId,
                     ServiceCenterId = @ServiceCenterId,
                     ServiceDate = @ServiceDate,
                     Description = @Description
                     WHERE ServiceRecordId = @ServiceRecordId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ServiceRecordId", serviceRecordId);
        command.Parameters.AddWithValue("@CarId", serviceRecord.CarId);
        command.Parameters.AddWithValue("@ServiceCenterId", serviceRecord.ServiceCenterId);
        command.Parameters.AddWithValue("@ServiceDate", serviceRecord.ServiceDate);
        command.Parameters.AddWithValue("@Description", serviceRecord.Description);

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
    [Route("api/servicerecords/{serviceRecordId:guid}")]
    public IActionResult Delete(Guid serviceRecordId)
    {
        string sql = """
                     DELETE FROM ServiceRecord WHERE ServiceRecordId = @ServiceRecordId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@ServiceRecordId", serviceRecordId);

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
