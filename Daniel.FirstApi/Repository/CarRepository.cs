using System.Data;
using Daniel.FirstApi;
using Npgsql;

namespace ConsoleApp5;

public class CarRepository
{
    #region Public Methods
    

    public void Get()
    {
        Car car = null;
        string sql = """
                     SELECT c.CarId, c.ModelId, c.VIN, c.ModelYear, m.ModelName
                     FROM Car c
                     JOIN Model m ON c.ModelId = m.ModelId
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        connection.Open();
        
        using var dataReader = command.ExecuteReader();
        while (dataReader.Read())
        {
            car = new Car();
            {
                car.CarId = (Guid)dataReader["CarId"];
                car.ModelId = (Guid)dataReader["ModelId"];
                car.ModelYear = (int)dataReader["ModelYear"];
                car.VIN = (string)dataReader["VIN"];
            }
            
            Console.WriteLine($"CarId: {car.CarId}, ModelId: {car.ModelId}, VIN: {car.VIN}, Year: {car.ModelYear}");
        }
    }
    
    public Car GetSingle(Guid carId)
    {
        Car car = null; 
        var sql = """
                  SELECT c.CarId, c.ModelId, m.ModelName, c.Vin, c.ModelYear
                  FROM Car c
                  JOIN Model m ON c.ModelId = m.ModelId
                  WHERE CarId = @CarId
                  """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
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
        return car;
    }

    public void Insert(Car car)
    {
        string sql = """
                     INSERT INTO CAR (CarId, ModelId, VIN, ModelYear) 
                     VALUES (@CarId, @ModelId, @VIN, @ModelYear)
                     """;
        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        command.Parameters.AddWithValue("@Vin", car.VIN);
        command.Parameters.AddWithValue("@CarId", car.CarId);
        command.Parameters.AddWithValue("@ModelId", car.ModelId);
        command.Parameters.AddWithValue("@ModelYear", car.ModelYear);
        
        connection.Open();
        command.ExecuteNonQuery(); 
    }
    
    
    public void Update(Car car)
    {
        string sql = """
                     UPDATE Car SET 
                      Vin = @Vin, 
                      ModelYear = @ModelYear
                     WHERE CarId = @CarId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost;Database=newcarbase;Username=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;

        GetParameters(car, command);

        connection.Open();
        command.ExecuteNonQuery();
    }

    
    public void Delete(Guid carId)
    {
        string sql = """
                     DELETE FROM Car WHERE CarId = @CarId
                     """;

        using var connection = new NpgsqlConnection("Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;");
        using var command = new NpgsqlCommand(sql, connection);
        command.CommandType = CommandType.Text;
        command.Parameters.AddWithValue("@CarId", carId);
        connection.Open();
        command.ExecuteNonQuery();
    }
    
    #endregion   
  
    
    #region Private Methods
    private static void GetParameters(Car car, NpgsqlCommand command)
    {
        command.Parameters.AddWithValue("@Vin", car.VIN);
        command.Parameters.AddWithValue("@CarId", car.CarId);
        command.Parameters.AddWithValue("@ModelId", car.ModelId);
    }

    #endregion
}