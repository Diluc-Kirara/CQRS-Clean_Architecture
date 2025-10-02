using CQRSCharacter.APP.Interfaces;
using CQRSCharacter.Infastructure.Persistence;
using CQRSCharacter.Infastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRSCharacter.Infastructure;

public static class DepencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(sqlConnectionString));

        services.AddScoped<ICharacterWriteRepository, CharacterWriteRepository>();
        services.AddScoped<ICharacterReadRepository, CharacterReadRepository>();

        return services;
    }
}