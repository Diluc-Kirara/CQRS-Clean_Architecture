using CQRSGift.APP.Interfaces;
using CQRSGift.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSGift.Infastructure.Persistence.Repositories;

public class GiftReadRepository : IGiftReadRepository
{
     private readonly    AppDbContext _context;

     public GiftReadRepository(AppDbContext context)
     {
          _context = context;
          
     }
     public async Task<List<Gift>> GetAllAsync()
     {
          var books = await _context.Gifts.ToListAsync();
          return books;
     }

     public  async Task<Gift?> GetByIdAsync(long id)
     {
          return await _context.Gifts.FindAsync(id);
     }
}