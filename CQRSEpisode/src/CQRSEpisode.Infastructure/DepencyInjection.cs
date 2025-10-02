using CQRSEpisode.APP.Interfaces;
using CQRSEpisode.Infastructure.Persistence;
using CQRSEpisode.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRSEpisode.Infastructure;

public static class DepencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<IEpisodeWriteRepository, EpisodeWriteRepository>();
        services.AddScoped<IEpisodeReadRepository, EpisodeReadRepository>();

        return services;
    }
}