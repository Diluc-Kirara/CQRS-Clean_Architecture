using CQRSEpisode.APP.Interfaces;
using CQRSEpisode.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSEpisode.Infastructure.Persistence.Repositories;

public class EpisodeReadRepository : IEpisodeReadRepository
{
     private readonly    AppDbContext _context;

     public EpisodeReadRepository(AppDbContext context)
     {
          _context = context;
          
     }
     public async Task<List<Episode>> GetAllAsync()
     {
          var books = await _context.Episodes.ToListAsync();
          return books;
     }

     public  async Task<Episode?> GetByIdAsync(long id)
     {
          return await _context.Episodes.FindAsync(id);
     }
}