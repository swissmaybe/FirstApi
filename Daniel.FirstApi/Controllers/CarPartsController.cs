using System.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Daniel.FirstApi.Controllers;

[ApiController]
public class CarPartsController : ControllerBase
{
     [HttpGet]
    [Route("api/carparts")]
    public ActionResult<List<CarParts>> Get()
    {
        var carparts = new List<CarParts>();
        string sql = """
                     SELECT CarId, PartId, Quantity
                     FROM CarParts
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            carparts.Add(new CarParts()
            {
                CarId = (Guid)dataReader["CarId"],
                PartId = (Guid)dataReader["PartId"],
                Quantity = (int)dataReader["Quantity"]
            }); 
        }
        
        return Ok(carparts);
    }

    
    [HttpGet]
    [Route("api/carparts/{carId:guid}/{partId:guid}")]
    public ActionResult<CarParts> GetSingle(Guid carId, Guid partId)
    {
        CarParts carParts = null;

        string sql = """
                     SELECT CarId, PartId, Quantity
                     FROM  CarParts
                     WHERE CarId = @CarId AND PartId = @PartId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@carId", carId);
        command.Parameters.AddWithValue("@partId", partId);

        connection.Open();
        using var dataReader = command.ExecuteReader();

        if (dataReader.Read())
        {
            carParts = new CarParts()
            {
                CarId = (Guid)dataReader["CarId"],
                PartId = (Guid)dataReader["PartId"],
                Quantity = (int)dataReader["Quantity"]
                
            };
        }

        if (carParts == null)
        {
            return NotFound(); 
        }

        return Ok(carParts); 
    }

    [HttpPost]
    [Route("api/carparts")]
    public ActionResult<Car> Create([FromBody]CarParts carParts)
    {
        string sql = """
                     INSERT INTO CarParts (CarId, PartId, Quantity)
                     VALUES (@CarId, @PartId, @Quantity)
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@CarId", carParts.CarId);
        command.Parameters.AddWithValue("@PartId", carParts.PartId);
        command.Parameters.AddWithValue("@Quantity", carParts.Quantity);
        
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
    [Route("api/carparts/{carId:guid}/{partId:guid}")]
    public IActionResult Update(Guid carId, Guid partId, [FromBody] CarParts carParts)
    {
        string sql = """
                     UPDATE CarParts SET 
                      Quantity = @Quantity
                     WHERE CarId = @CarId AND PartId = @PartId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@CarId", carId);
        command.Parameters.AddWithValue("@PartId", partId);
        command.Parameters.AddWithValue("@Quantity", carParts.Quantity);

        connection.Open();
        var result = command.ExecuteNonQuery();

        if (result == 1)
        {
            return this.StatusCode(200); 
        }
        else
        {
            return this.StatusCode(404); 
        }
    }

    

    [HttpDelete]
    [Route("api/carparts/{carId:guid}/{partId:guid}")]
    public IActionResult Delete(Guid carId, Guid partId)
    {
        string sql = """
                     DELETE FROM CarParts
                     WHERE CarId = @CarId AND PartId = @PartId;
                     """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@CarId", carId);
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