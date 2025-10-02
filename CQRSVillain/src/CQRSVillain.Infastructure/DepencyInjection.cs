using CQRSVillain.APP.Interfaces;
using CQRSVillain.Infastructure.Persistence;
using CQRSVillain.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRSVillain.Infastructure;

public static class DepencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<IVillainWriteRepository, VillainWriteRepository>();
        services.AddScoped<IVillainReadRepository, VillainReadRepository>();

        return services;
    }
}