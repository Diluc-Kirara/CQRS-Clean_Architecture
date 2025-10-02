using CQRSHero.APP.Interfaces;
using CQRSHero.Domain.Entities;

namespace CQRSHero.Infastructure.Persistence.Repositories;

public class HeroWriteRepository : IHeroWriteRepository
{
    private readonly AppDbContext _context;

    public HeroWriteRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<long> AddAsync(Hero hero)
    {
        await _context.Heros.AddAsync(hero);
        await _context.SaveChangesAsync();
        return hero.Id;
    }

    public async Task DeleteAsync(long heroId)
    {
         _context.Remove(_context.Heros.Single(x => x.Id == heroId));
         await _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(Hero hero)
    {
        _context.Heros.Update(hero);
        return _context.SaveChangesAsync();
    }
}