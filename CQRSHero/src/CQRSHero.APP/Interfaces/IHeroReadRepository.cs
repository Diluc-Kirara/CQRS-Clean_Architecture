using CQRSHero.Domain.Entities;

namespace CQRSHero.APP.Interfaces;

public interface IHeroReadRepository
{
    Task<Hero?> GetByIdAsync(long id);
    Task<List<Hero>> GetAllAsync();
}