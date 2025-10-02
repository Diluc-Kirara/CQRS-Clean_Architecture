using CQRSHero.APP.Interfaces;
using CQRSHero.Infastructure.Persistence;
using CQRSHero.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRSHero.Infastructure;

public static class DepencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<IHeroWriteRepository, HeroWriteRepository>();
        services.AddScoped<IHeroReadRepository, HeroReadRepository>();

        return services;
    }
}