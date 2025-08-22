using System.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Daniel.FirstApi.Controllers;

[ApiController]
public class SaleController : ControllerBase
{
    [HttpGet]
    [Route("api/sales")]
    public ActionResult<List<Sale>> Get()
    {
        var sales = new List<Sale>();
        string sql = """
                     SELECT SaleId, CarId, CustomerId, SaleDate, SalePrice
                     FROM Sale
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();

        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            sales.Add(new Sale()
            {
                SaleId = (Guid)dataReader["SaleId"],
                CarId = (Guid)dataReader["CarId"],
                CustomerId = (Guid)dataReader["CustomerId"],
                SaleDate = (DateTime)dataReader["SaleDate"],
                SalePrice = (decimal)dataReader["SalePrice"]
            });
        }

        return Ok(sales);
    }

    [HttpGet]
    [Route("api/sales/{saleId:guid}")]
    public ActionResult<Sale> GetSingle(Guid saleId)
    {
        Sale sale = null;

        string sql = """
                     SELECT SaleId, CarId, CustomerId, SaleDate, SalePrice
                     FROM Sale
                     WHERE SaleId = @SaleId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@SaleId", saleId);

        connection.Open();
        using var dataReader = command.ExecuteReader();

        if (dataReader.Read())
        {
            sale = new Sale()
            {
                SaleId = (Guid)dataReader["SaleId"],
                CarId = (Guid)dataReader["CarId"],
                CustomerId = (Guid)dataReader["CustomerId"],
                SaleDate = (DateTime)dataReader["SaleDate"],
                SalePrice = (decimal)dataReader["SalePrice"]
            };
        }

        if (sale == null)
        {
            return NotFound();
        }

        return Ok(sale);
    }

    [HttpPost]
    [Route("api/sales")]
    public ActionResult<Sale> Create([FromBody] Sale sale)
    {
        string sql = """
                     INSERT INTO Sale (SaleId, CarId, CustomerId, SaleDate, SalePrice)
                     VALUES (@SaleId, @CarId, @CustomerId, @SaleDate, @SalePrice)
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@SaleId", sale.SaleId);
        command.Parameters.AddWithValue("@CarId", sale.CarId);
        command.Parameters.AddWithValue("@CustomerId", sale.CustomerId);
        command.Parameters.AddWithValue("@SaleDate", sale.SaleDate);
        command.Parameters.AddWithValue("@SalePrice", sale.SalePrice);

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
    [Route("api/sales/{saleId:guid}")]
    public IActionResult Update(Guid saleId, [FromBody] Sale sale)
    {
        string sql = """
                     UPDATE Sale SET
                     CarId = @CarId,
                     CustomerId = @CustomerId,
                     SaleDate = @SaleDate,
                     SalePrice = @SalePrice
                     WHERE SaleId = @SaleId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@SaleId", saleId);
        command.Parameters.AddWithValue("@CarId", sale.CarId);
        command.Parameters.AddWithValue("@CustomerId", sale.CustomerId);
        command.Parameters.AddWithValue("@SaleDate", sale.SaleDate);
        command.Parameters.AddWithValue("@SalePrice", sale.SalePrice);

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
    [Route("api/sales/{saleId:guid}")]
    public IActionResult Delete(Guid saleId)
    {
        string sql = """
                     DELETE FROM Sale WHERE SaleId = @SaleId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@SaleId", saleId);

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
