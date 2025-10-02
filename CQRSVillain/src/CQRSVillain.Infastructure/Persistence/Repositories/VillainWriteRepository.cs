using CQRSVillain.APP.Interfaces;
using CQRSVillain.Domain.Entities;

namespace CQRSVillain.Infastructure.Persistence.Repositories;

public class VillainWriteRepository : IVillainWriteRepository
{
    private readonly AppDbContext _context;

    public VillainWriteRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<long> AddAsync(Villain villain)
    {
        await _context.Villains.AddAsync(villain);
        await _context.SaveChangesAsync();
        return villain.Id;
    }

    public async Task DeleteAsync(long villainId)
    {
         _context.Remove(_context.Villains.Single(x => x.Id == villainId));
         await _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(Villain villain)
    {
        _context.Villains.Update(villain);
        return _context.SaveChangesAsync();
    }
}