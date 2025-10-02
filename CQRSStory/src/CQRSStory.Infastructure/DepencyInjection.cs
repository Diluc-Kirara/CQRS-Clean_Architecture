using CQRSStory.APP.Interfaces;
using CQRSStory.Infastructure.Persistence;
using CQRSStory.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRSStory.Infastructure;

public static class DepencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<IStoryWriteRepository, StoryWriteRepository>();
        services.AddScoped<IStoryReadRepository, StoryReadRepository>();

        return services;
    }
}