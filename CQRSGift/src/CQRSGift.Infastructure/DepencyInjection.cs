using CQRSGift.APP.Interfaces;
using CQRSGift.Infastructure.Persistence;
using CQRSGift.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRSGift.Infastructure;

public static class DepencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<IGiftWriteRepository, GiftWriteRepository>();
        services.AddScoped<IGiftReadRepository, GiftReadRepository>();

        return services;
    }
}