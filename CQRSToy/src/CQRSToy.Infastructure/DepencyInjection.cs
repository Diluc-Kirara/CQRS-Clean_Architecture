using CQRSToy.APP.Interfaces;
using CQRSToy.Infastructure.Persistence;
using CQRSToy.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRSToy.Infastructure;

public static class DepencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<IToyWriteRepository, ToyWriteRepository>();
        services.AddScoped<IToyReadRepository, ToyReadRepository>();

        return services;
    }
}