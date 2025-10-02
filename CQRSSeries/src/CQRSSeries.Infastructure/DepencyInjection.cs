using CQRSSeries.APP.Interfaces;
using CQRSSeries.Infastructure.Persistence;
using CQRSSeries.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRSSeries.Infastructure;

public static class DepencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<ISeriesWriteRepository, SeriesWriteRepository>();
        services.AddScoped<ISeriesReadRepository, SeriesReadRepository>();

        return services;
    }
}