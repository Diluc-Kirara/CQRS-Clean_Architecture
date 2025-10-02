using CQRSGift.Domain.Entities;

namespace CQRSGift.APP.Interfaces;

public interface IGiftWriteRepository
{
    Task<long> AddAsync(Gift gift);
    Task UpdateAsync(Gift gift);
    Task DeleteAsync(long giftId);
}