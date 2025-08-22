using System.Data;
using Daniel.FirstApi;
using Npgsql;

namespace ConsoleApp5;

public class CustomerRepository
{
    #region Public Methods
    
    public void Get()
    {
        Customer customer = null;
        string sql = """
                     SELECT CustomerId, FirstName, LastName, Email
                     From Customer
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text; 
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            customer = new Customer();
            {
                customer.CustomerId = (Guid)dataReader["CustomerId"];
                customer.FirstName = (string)dataReader["FirstName"];
                customer.LastName = (string)dataReader["LastName"];
                customer.Email = (string)dataReader["Email"];
            }
            
            Console.WriteLine($"CustomerId: {customer.CustomerId}, FirstName: {customer.FirstName}, LastName: {customer.LastName}, Email: {customer.Email}");
        }
        
    }

    public Customer GetSingle(Guid customerId)
    {
        Customer customer = null;
        string sql = """
                     SELECT CustomerId, FirstName, LastName, Email
                     From Customer
                     WHERE CustomerId = @CustomerId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text; 
        command.Parameters.AddWithValue("@CustomerId", customerId);
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        if (dataReader.Read())
        {
            customer = new Customer();
            {
                customer.CustomerId = (Guid)dataReader["CustomerId"];
                customer.FirstName = (string)dataReader["FirstName"];
                customer.LastName = (string)dataReader["LastName"];
                customer.Email = (string)dataReader["Email"];
            }
        }
        
        return customer;
    }

    public void Insert(Customer customer)
    {
        string sql = """
                     INSERT INTO Customer (CustomerId, FirstName, LastName, Email)
                     VALUES (@CustomerId, @FirstName, @LastName, @Email)
                     """; 
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(customer, command);

        connection.Open();
        command.ExecuteNonQuery();
    }
    

    public void Update(Customer customer)
    {
        string sql = """
                     UPDATE Customer SET
                     FirstName = @FirstName,
                     LastName = @LastName,
                     Email = @Email
                     Where CustomerId = @CustomerId
                     """;
        
        using var connection = new NpgsqlConnection("Host=localhost;Database=newcarbase;Username=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        
        GetParameters(customer, command);
        
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(Guid customerId)
    {
        string sql = """
                     DELETE FROM Customer WHERE CustomerId = @CustomerId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@CustomerId", customerId);
        connection.Open();
        command.ExecuteNonQuery();
    }
    
    #endregion Public Methods
    
    #region Private Methods
    private static void GetParameters(Customer customer, NpgsqlCommand command)
    {
        command.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
        command.Parameters.AddWithValue("@FirstName", customer.FirstName);
        command.Parameters.AddWithValue("@LastName", customer.LastName);
        command.Parameters.AddWithValue("@Email", customer.Email);
    }
    
    #endregion Private Methods
}