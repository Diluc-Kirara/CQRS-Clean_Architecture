using CQRSGame.APP.Interfaces;
using CQRSGame.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSGame.Infastructure.Persistence.Repositories;

public class GameReadRepository : IGameReadRepository
{
     private readonly    AppDbContext _context;

     public GameReadRepository(AppDbContext context)
     {
          _context = context;
          
     }
     public async Task<List<Game>> GetAllAsync()
     {
          var books = await _context.Games.ToListAsync();
          return books;
     }

     public  async Task<Game?> GetByIdAsync(long id)
     {
          return await _context.Games.FindAsync(id);
     }
}