using church.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace church.Service.Config;

public static class DbSettings
{
    public static string ConfigureDbContexts(IServiceCollection services, IConfiguration config)
    {
        var dbHost = config.GetSection("Db:Host").Value;
        var dbName = config.GetSection("Db:Name").Value;
        var dbUser = config.GetSection("Db:User").Value;
        var dbPassword = config.GetSection("Db:Password").Value;
        if (string.IsNullOrEmpty(dbHost) ||
            string.IsNullOrEmpty(dbName) ||
            string.IsNullOrEmpty(dbUser) ||
            string.IsNullOrEmpty(dbPassword)
           )
            throw new ArgumentNullException(nameof(ConfigureDbContexts), "Missing app setting of db connection.");
        var dbConnection = $"Host={dbHost};Database={dbName};Username={dbUser};Password={dbPassword}";

        services.AddDbContext<ChurchDbContext>(options =>
        {
            options.UseNpgsql(dbConnection, npgsqlOptions =>
                npgsqlOptions.CommandTimeout(300)
            );
        });
        return dbConnection;
    }
}