using CQRSVillain.APP.Interfaces;
using CQRSVillain.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSVillain.Infastructure.Persistence.Repositories;

public class VillainReadRepository : IVillainReadRepository
{
     private readonly    AppDbContext _context;

     public VillainReadRepository(AppDbContext context)
     {
          _context = context;
          
     }
     public async Task<List<Villain>> GetAllAsync()
     {
          var books = await _context.Villains.ToListAsync();
          return books;
     }

     public  async Task<Villain?> GetByIdAsync(long id)
     {
          return await _context.Villains.FindAsync(id);
     }
}