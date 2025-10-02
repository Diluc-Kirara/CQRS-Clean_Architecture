using CQRSGift.Domain.Entities;

namespace CQRSGift.APP.Interfaces;

public interface IGiftReadRepository
{
    Task<Gift?> GetByIdAsync(long id);
    Task<List<Gift>> GetAllAsync();
}