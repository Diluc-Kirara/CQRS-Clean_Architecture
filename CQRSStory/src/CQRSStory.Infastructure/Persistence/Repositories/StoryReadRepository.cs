using CQRSStory.APP.Interfaces;
using CQRSStory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSStory.Infastructure.Persistence.Repositories;

public class StoryReadRepository : IStoryReadRepository
{
     private readonly    AppDbContext _context;

     public StoryReadRepository(AppDbContext context)
     {
          _context = context;
          
     }
     public async Task<List<Story>> GetAllAsync()
     {
          var books = await _context.Storys.ToListAsync();
          return books;
     }

     public  async Task<Story?> GetByIdAsync(long id)
     {
          return await _context.Storys.FindAsync(id);
     }
}