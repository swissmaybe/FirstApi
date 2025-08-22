using System.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Daniel.FirstApi.Controllers;

[ApiController]
public class CustomerController : ControllerBase
{
    [HttpGet]
    [Route("api/customers")]
    public ActionResult<List<Customer>> Get()
    {
        var customers = new List<Customer>();
        string sql = """
                     SELECT CustomerId, FirstName, LastName, Email
                     From Customer
                     """;
        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();

        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
           customers.Add(new Customer()
            {
                CustomerId = (Guid)dataReader["CustomerId"],
                FirstName = (string)dataReader["FirstName"],
                LastName = (string)dataReader["LastName"],
                Email = (string)dataReader["Email"]
            });
        }

        return Ok(customers);
    }


    [HttpGet]
    [Route("api/customers/{customerId:guid}")]
    public ActionResult<Customer> GetSingle(Guid customerId)
    {
        Customer customer = null;

        string sql = """
                     SELECT CustomerId, FirstName, LastName, Email
                     From Customer
                     WHERE CustomerId = @CustomerId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@CustomerId", customerId);

        connection.Open();
        using var dataReader = command.ExecuteReader();

        if (dataReader.Read())
        {
            customer = new Customer()
            {
                CustomerId = (Guid)dataReader["CustomerId"],
                FirstName = (string)dataReader["FirstName"],
                LastName = (string)dataReader["LastName"], 
                Email = (string)dataReader["Email"]

            };
        }

        if (customer == null)
        {
            return NotFound();
        }

        return Ok(customer);
    }

    [HttpPost]
    [Route("api/customers")]
    public ActionResult<Customer> Create([FromBody] Customer customer)
    {
        string sql = """
                     INSERT INTO Customer (CustomerId, FirstName, LastName, Email)
                     VALUES (@CustomerId, @FirstName, @LastName, @Email)
                     """;
        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
        command.Parameters.AddWithValue("@FirstName", customer.FirstName);
        command.Parameters.AddWithValue("@LastName", customer.LastName);
        command.Parameters.AddWithValue("@Email", customer.Email);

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
    [Route("api/customers/{customerId:guid}")]
    public IActionResult Update(Guid customerId, [FromBody] Customer customer)
    {
        string sql = """
                     UPDATE Customer SET
                     FirstName = @FirstName,
                     LastName = @LastName,
                     Email = @Email
                     Where CustomerId = @CustomerId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@CustomerId", customerId);
        command.Parameters.AddWithValue("@FirstName", customer.FirstName);
        command.Parameters.AddWithValue("@LastName", customer.LastName);
        command.Parameters.AddWithValue("@Email", customer.Email);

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
    [Route("api/customers/{customerId:guid}")]
    public IActionResult Delete(Guid customerId)
    {
        string sql = """
                     DELETE FROM Customer WHERE CustomerId = @CustomerId
                     """;

        using var connection =
            new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@CustomerId", customerId);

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
