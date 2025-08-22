using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using Npgsql;

namespace Daniel.FirstApi.Controllers;

[ApiController]
public class CarController : ControllerBase
{
    public CarController()
    {
        this.SettingsService = new SettingsService();
    }
    
    private SettingsService SettingsService { get; }
    
    [HttpGet]
    [Route("api/cars")]
    public ActionResult<List<Car>> Get()
    {
        var cars = new List<Car>();
        string sql = """
                     SELECT c.CarId, c.ModelId, c.VIN, c.ModelYear, m.ModelName
                     FROM Car c
                     JOIN Model m ON c.ModelId = m.ModelId
                     """;
        using var connection = new NpgsqlConnection(this.SettingsService.ConnectionString);
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            cars.Add(new Car()
            {
                CarId = (Guid)dataReader["CarId"],
                ModelId = (Guid)dataReader["ModelId"],
                ModelYear = (int)dataReader["ModelYear"],
                VIN = (string)dataReader["VIN"]
            }); 
        }
        
        return Ok(cars);
    }

    
    [HttpGet]
    [Route("api/cars/{carId:guid}")]
    public ActionResult<Car> GetSingle(Guid carId)
    {
        Car car = null;

        string sql = """
                     SELECT c.CarId, c.ModelId, c.VIN, c.ModelYear, m.ModelName
                     FROM Car c
                     JOIN Model m ON c.ModelId = m.ModelId
                     WHERE c.CarId = @CarId
                     """;

        using var connection = new NpgsqlConnection(this.SettingsService.ConnectionString);
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@CarId", carId);

        connection.Open();
        using var dataReader = command.ExecuteReader();

        if (dataReader.Read())
        {
            car = new Car()
            {
                CarId = (Guid)dataReader["CarId"],
                ModelId = (Guid)dataReader["ModelId"],
                VIN = (string)dataReader["VIN"],
                ModelYear = (int)dataReader["ModelYear"]
                
            };
        }

        if (car == null)
        {
            return NotFound(); 
        }

        return Ok(car); 
    }


    [HttpPost]
    [Route("api/cars")]
    public ActionResult<Car> Create([FromBody]Car car)
    {
        string sql = """
                     INSERT INTO CAR (CarId, ModelId, VIN, ModelYear) 
                     VALUES (@CarId, @ModelId, @VIN, @ModelYear)
                     """;
        using var connection = new NpgsqlConnection(this.SettingsService.ConnectionString);
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@Vin", car.VIN);
        command.Parameters.AddWithValue("@CarId", car.CarId);
        command.Parameters.AddWithValue("@ModelId", car.ModelId);
        command.Parameters.AddWithValue("@ModelYear", car.ModelYear);
        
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
        // car.CarId =  Guid.NewGuid();
        // Cars.Add(car);
        // return CreatedAtAction(nameof(GetSingle), new { CarId = car.CarId }, car);
    }

    [HttpPut]
    [Route("api/cars/{carId:guid}")]
    public IActionResult Update(Guid carId, [FromBody] Car car)
    {
        string sql = """
                     UPDATE Car
                     SET VIN = @VIN,
                         ModelYear = @ModelYear,
                         ModelId = @ModelId
                     WHERE CarId = @CarId;
                     """;

        using var connection = new NpgsqlConnection(this.SettingsService.ConnectionString);
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@VIN", car.VIN);
        command.Parameters.AddWithValue("@ModelYear", car.ModelYear);
        command.Parameters.AddWithValue("@ModelId", car.ModelId);
        command.Parameters.AddWithValue("@CarId", carId);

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
    [Route("api/cars/{carId:guid}")]
    public IActionResult Delete(Guid carId)
    {
        string carSql = """
                     DELETE FROM Car
                     WHERE CarId = @CarId
                     """;
        
        string serviceRecordSql = """
                     DELETE FROM ServiceRecord WHERE CarId = @CarId
                     """;
        
        string saleSql = """
                     DELETE FROM Sale WHERE CarId = @CarId
                     """;
        
        string carPartsSql = """
                     DELETE FROM CarParts
                     WHERE CarId = @CarId
                     """;

        using var connection = new NpgsqlConnection(this.SettingsService.ConnectionString);
        
        connection.Open();
        
        using var transaction = connection.BeginTransaction();

        var success = true; 
        // delete ServiceRecord 
        using var serviceRecordCommand = new NpgsqlCommand(serviceRecordSql, connection);
        serviceRecordCommand.CommandType = CommandType.Text;

        serviceRecordCommand.Parameters.AddWithValue("@CarId", carId);
        
        serviceRecordCommand.ExecuteNonQuery();

        
        
        // delete Sale 
        using var saleCommand = new NpgsqlCommand(saleSql, connection);
        saleCommand.CommandType = CommandType.Text;

        saleCommand.Parameters.AddWithValue("@CarId", carId);

       
        saleCommand.ExecuteNonQuery();

        
        
        // delete CarParts 
        using var carPartsCommand = new NpgsqlCommand(carPartsSql, connection);
        carPartsCommand.CommandType = CommandType.Text;

        carPartsCommand.Parameters.AddWithValue("@CarId", carId);

        
        carPartsCommand.ExecuteNonQuery();

       
        
        // delete Car 
        using var carCommand = new NpgsqlCommand(carSql, connection);
        carCommand.CommandType = CommandType.Text;

        carCommand.Parameters.AddWithValue("@CarId", carId);

        
        var result = carCommand.ExecuteNonQuery();

        if (result == 1)
        {
            transaction.Commit();
            return this.StatusCode(204); 
        }
        else
        {
            transaction.Rollback();
            return this.StatusCode(404); 
        }
        
        
    }

            
}

