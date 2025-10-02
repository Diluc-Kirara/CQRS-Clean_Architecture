using CQRSCharacter.Domain.Entities;

namespace CQRSCharacter.APP.Interfaces;

public interface ICharacterReadRepository
{
    Task<Character?> GetByIdAsync(long id);
    Task<List<Character>> GetAllAsync();
}