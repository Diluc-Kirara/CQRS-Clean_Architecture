using CQRSCharacter.APP.Interfaces;
using CQRSCharacter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CQRSCharacter.Infastructure.Persistence.Repositories;

public class CharacterReadRepository : ICharacterReadRepository
{
     private readonly    AppDbContext _context;

     public CharacterReadRepository(AppDbContext context)
     {
          _context = context;
          
     }
     public async Task<List<Character>> GetAllAsync()
     {
          var books = await _context.Characters.ToListAsync();
          return books;
     }

     public  async Task<Character?> GetByIdAsync(long id)
     {
          return await _context.Characters.FindAsync(id);
     }
}