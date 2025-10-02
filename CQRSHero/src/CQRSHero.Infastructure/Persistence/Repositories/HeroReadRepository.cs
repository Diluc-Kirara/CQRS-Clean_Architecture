using CQRSHero.APP.Interfaces;
using CQRSHero.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSHero.Infastructure.Persistence.Repositories;

public class HeroReadRepository : IHeroReadRepository
{
     private readonly    AppDbContext _context;

     public HeroReadRepository(AppDbContext context)
     {
          _context = context;
          
     }
     public async Task<List<Hero>> GetAllAsync()
     {
          var books = await _context.Heros.ToListAsync();
          return books;
     }

     public  async Task<Hero?> GetByIdAsync(long id)
     {
          return await _context.Heros.FindAsync(id);
     }
}