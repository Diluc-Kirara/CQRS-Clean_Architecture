using CQRSCharacter.APP.Interfaces;
using CQRSCharacter.Domain.Entities;

namespace CQRSCharacter.Infastructure.Persistence.Repositories;

public class CharacterWriteRepository : ICharacterWriteRepository
{
    private readonly AppDbContext _context;

    public CharacterWriteRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<long> AddAsync(Character character)
    {
        await _context.Characters.AddAsync(character);
        await _context.SaveChangesAsync();
        return character.Id;
    }

    public async Task DeleteAsync(long characterId)
    {
         _context.Remove(_context.Characters.Single(x => x.Id == characterId));
         await _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(Character character)
    {
        _context.Characters.Update(character);
        return _context.SaveChangesAsync();
    }
}