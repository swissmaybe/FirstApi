using System.Data;
using Daniel.FirstApi;
using Npgsql;

namespace ConsoleApp5;

public class ServiceRecordRepository
{
    #region Public Methods
    
    public void Get()
    {
        ServiceRecord serviceRecord = null;
        string sql = """
                     SELECT ServiceRecordId, CarId, ServiceCenterId, ServiceDate, Description
                     FROM ServiceRecord
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text; 
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            serviceRecord = new ServiceRecord();
            {
                serviceRecord.ServiceRecordId = (Guid)dataReader["ServiceRecordId"];
                serviceRecord.CarId = (Guid)dataReader["CarId"];
                serviceRecord.ServiceCenterId = (Guid)dataReader["ServiceCenterId"];
                serviceRecord.ServiceDate = (DateTime)dataReader["ServiceDate"];
                serviceRecord.Description = (string)dataReader["Description"];
              
                
            }
            
            Console.WriteLine($"ServiceRecordId: {serviceRecord.ServiceCenterId}, CarId: {serviceRecord.CarId}, ServiceCenterId: {serviceRecord.ServiceCenterId},  ServiceDate: {serviceRecord.ServiceDate}, Description: {serviceRecord.Description}");
        }
    }
    
    public ServiceRecord GetSingle(Guid serviceRecordId)
    {
        ServiceRecord serviceRecord = null; 
        var sql = """
                     SELECT ServiceRecordId, CarId, ServiceCenterId, ServiceDate, Description
                     FROM ServiceRecord
                     WHERE ServiceRecordId = @ServiceRecordId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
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
        return serviceRecord;
    }
    
    public void Insert(ServiceRecord serviceRecord)
    {
        string sql = """
                     INSERT INTO ServiceRecord (ServiceRecordId, CarId, ServiceCenterId, ServiceDate, Description) 
                     VALUES (@ServiceRecordId, @CarId, @ServiceCenterId, @ServiceDate, @Description)
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(serviceRecord, command);

        connection.Open();
        command.ExecuteNonQuery(); 
    }
    
    public void Update(ServiceRecord serviceRecord)
    {
        string sql = """
                     UPDATE ServiceRecord SET 
                      CarId = @CarId,
                      ServiceCenterId = @ServiceCenterId,
                      ServiceDate = @ServiceDate,
                      Description = @Description
                     WHERE ServiceRecordId = @ServiceRecordId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost;Database=newcarbase;Username=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(serviceRecord, command);

        connection.Open();
        command.ExecuteNonQuery();
    }
    
    public void Delete(Guid serviceRecordId)
    {
        string sql = """
                     DELETE FROM ServiceRecord WHERE ServiceRecordId = @ServiceRecordId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@ServiceRecordId", serviceRecordId);
        
        connection.Open();
        command.ExecuteNonQuery();
    }
    
    #endregion Public Methods


    #region Private Methods
    private static void GetParameters(ServiceRecord serviceRecord, NpgsqlCommand command)
    {
        command.Parameters.AddWithValue("@ServiceRecordId", serviceRecord.ServiceRecordId);
        command.Parameters.AddWithValue("@CarId", serviceRecord.CarId);
        command.Parameters.AddWithValue("@ServiceCenterId", serviceRecord.ServiceCenterId);
        command.Parameters.AddWithValue("@ServiceDate", serviceRecord.ServiceDate);
        command.Parameters.AddWithValue("@Description", serviceRecord.Description);
    }
    
    #endregion Private Methods
}