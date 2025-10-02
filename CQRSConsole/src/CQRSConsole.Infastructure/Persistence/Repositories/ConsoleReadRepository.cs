using CQRSConsole.APP.Interfaces;
using CQRSConsole.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSConsole.Infastructure.Persistence.Repositories;

public class ConsoleReadRepository : IConsoleReadRepository
{
     private readonly    AppDbContext _context;

     public ConsoleReadRepository(AppDbContext context)
     {
          _context = context;
          
     }
     public async Task<List<Domain.Entities.Console>> GetAllAsync()
     {
          var books = await _context.Consoles.ToListAsync();
          return books;
     }

     public  async Task<Domain.Entities.Console?> GetByIdAsync(long id)
     {
          return await _context.Consoles.FindAsync(id);
     }
}