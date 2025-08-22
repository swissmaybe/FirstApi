using System.Data;
using Daniel.FirstApi;
using Npgsql;

namespace ConsoleApp5;

public class ServiceCenterRepository
{
    #region Public Methods
    
    public void Get()
    {
        ServiceCenter serviceCenter = null;
        string sql = """
                     SELECT ServiceCenterId, CenterName, Location
                     FROM ServiceCenter
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            serviceCenter = new ServiceCenter();
            {
                serviceCenter.ServiceCenterId = (Guid)dataReader["ServiceCenterId"];
                serviceCenter.CenterName = (string)dataReader["CenterName"];
                serviceCenter.Location = (string)dataReader["Location"];
                
            }
            
            Console.WriteLine($"ServiceCenterId: {serviceCenter.ServiceCenterId},  CenterName: {serviceCenter.CenterName}, Location: {serviceCenter.Location}");
        }
    }
    
    public ServiceCenter GetSingle(Guid serviceCenterId)
    {
        ServiceCenter serviceCenter = null; 
        var sql = """
                  SELECT ServiceCenterId, CenterName, Location
                  FROM ServiceCenter
                  WHERE ServiceCenterId = @ServiceCenterId
                  """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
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
               Location = (string)dataReader["Location"], 
            }; 

        }
        return serviceCenter;
    }
    
    public void Insert(ServiceCenter serviceCenter)
    {
        string sql = """
                     INSERT INTO ServiceCenter (ServiceCenterId, CenterName, Location) 
                     VALUES (@ServiceCenterId, @CenterName, @Location)
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(serviceCenter, command);

        connection.Open();
        command.ExecuteNonQuery(); 
    }

    public void Update(ServiceCenter serviceCenter)
    {
        string sql = """
                     UPDATE ServiceCenter SET 
                      CenterName = @CenterName,
                      Location = @Location
                     WHERE ServiceCenterId = @ServiceCenterId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost;Database=newcarbase;Username=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(serviceCenter, command);

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(Guid serviceCenterId)
    {
        string sql = """
                     DELETE FROM ServiceCenter WHERE ServiceCenterId = @ServiceCenterId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@ServiceCenterId", serviceCenterId);
        connection.Open();
        command.ExecuteNonQuery();
    }
   
    #endregion Public Methods
    
    
    #region Private Methods
    private static void GetParameters(ServiceCenter serviceCenter, NpgsqlCommand command)
    {
        command.Parameters.AddWithValue("@ServiceCenterId", serviceCenter.ServiceCenterId);
        command.Parameters.AddWithValue("@CenterName", serviceCenter.CenterName);
        command.Parameters.AddWithValue("@Location", serviceCenter.Location);
    }
    
    #endregion Private Methods
}