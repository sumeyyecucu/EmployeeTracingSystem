using Microsoft.Extensions.Configuration;

namespace EmployeeTracing.Persistence;

public static class Configuration
{
    public static string GetConnectionString
    {
        get
        {
            var configurationManager = new ConfigurationManager();
            configurationManager.SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../../Presentation/EmployeeTracing.MVC"));
            Console.WriteLine("Directory" +Directory.GetCurrentDirectory());
            configurationManager.AddJsonFile("appsettings.json");
            return configurationManager.GetConnectionString("PostgreSQL")
                   ?? throw new InvalidOperationException("Connection string 'PostgreSQL' not found.");
        }
    }

} 
