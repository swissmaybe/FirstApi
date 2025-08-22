namespace Daniel.FirstApi;

public class SettingsService
{
    public SettingsService()
    {
        this.ConnectionString = "Host=localhost:5432;Database=newcarbase;UserName=postgres;Password=1234;"; 
    }
    public string ConnectionString { get; }
    
}