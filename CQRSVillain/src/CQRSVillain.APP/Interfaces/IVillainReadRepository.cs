using CQRSVillain.Domain.Entities;

namespace CQRSVillain.APP.Interfaces;

public interface IVillainReadRepository
{
    Task<Villain?> GetByIdAsync(long id);
    Task<List<Villain>> GetAllAsync();
}