using Microsoft.Extensions.Configuration;

namespace Lab4_Polyclinic.Repositories;

public class PostgresConnectionString : IConnectionString
{
    public string ConnectionString { get; }

    public PostgresConnectionString(IConfiguration configuration)
    {
        ConnectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("В appsettings.json нет ConnectionStrings:DefaultConnection.");
    }
}
