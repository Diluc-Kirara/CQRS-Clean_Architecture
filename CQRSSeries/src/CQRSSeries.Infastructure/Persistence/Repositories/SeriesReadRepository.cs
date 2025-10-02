using CQRSSeries.APP.Interfaces;
using CQRSSeries.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSSeries.Infastructure.Persistence.Repositories;

public class SeriesReadRepository : ISeriesReadRepository
{
     private readonly    AppDbContext _context;

     public SeriesReadRepository(AppDbContext context)
     {
          _context = context;
          
     }
     public async Task<List<Series>> GetAllAsync()
     {
          var books = await _context.Seriess.ToListAsync();
          return books;
     }

     public  async Task<Series?> GetByIdAsync(long id)
     {
          return await _context.Seriess.FindAsync(id);
     }
}