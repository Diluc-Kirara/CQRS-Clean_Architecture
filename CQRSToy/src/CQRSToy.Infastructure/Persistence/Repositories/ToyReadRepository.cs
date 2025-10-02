using CQRSToy.APP.Interfaces;
using CQRSToy.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSToy.Infastructure.Persistence.Repositories;

public class ToyReadRepository : IToyReadRepository
{
     private readonly    AppDbContext _context;

     public ToyReadRepository(AppDbContext context)
     {
          _context = context;
          
     }
     public async Task<List<Toy>> GetAllAsync()
     {
          var books = await _context.Toys.ToListAsync();
          return books;
     }

     public  async Task<Toy?> GetByIdAsync(long id)
     {
          return await _context.Toys.FindAsync(id);
     }
}