using CQRSConsole.APP.Interfaces;
using CQRSConsole.Infastructure.Persistence;
using CQRSConsole.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRSConsole.Infastructure;

public static class DepencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<IConsoleWriteRepository, ConsoleWriteRepository>();
        services.AddScoped<IConsoleReadRepository, ConsoleReadRepository>();

        return services;
    }
}