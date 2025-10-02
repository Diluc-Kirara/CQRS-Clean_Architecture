using CQRSVillain.Domain.Entities;

namespace CQRSVillain.APP.Interfaces;

public interface IVillainWriteRepository
{
    Task<long> AddAsync(Villain villain);
    Task UpdateAsync(Villain villain);
    Task DeleteAsync(long villainId);
}