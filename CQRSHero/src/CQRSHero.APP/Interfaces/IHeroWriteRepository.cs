using CQRSHero.Domain.Entities;

namespace CQRSHero.APP.Interfaces;

public interface IHeroWriteRepository
{
    Task<long> AddAsync(Hero hero);
    Task UpdateAsync(Hero hero);
    Task DeleteAsync(long heroId);
}