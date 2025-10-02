using CQRSCharacter.Domain.Entities;

namespace CQRSCharacter.APP.Interfaces;

public interface ICharacterWriteRepository
{
    Task<long> AddAsync(Character character);
    Task UpdateAsync(Character character);
    Task DeleteAsync(long characterId);
}