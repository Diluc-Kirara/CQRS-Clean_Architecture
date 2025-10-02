using CQRSGame.APP.Interfaces;
using CQRSGame.Infastructure.Persistence;
using CQRSGame.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRSGame.Infastructure;

public static class DepencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<IGameWriteRepository, GameWriteRepository>();
        services.AddScoped<IGameReadRepository, GameReadRepository>();

        return services;
    }
}