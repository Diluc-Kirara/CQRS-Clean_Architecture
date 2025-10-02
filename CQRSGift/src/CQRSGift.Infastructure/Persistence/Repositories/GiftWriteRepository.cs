using CQRSGift.APP.Interfaces;
using CQRSGift.Domain.Entities;

namespace CQRSGift.Infastructure.Persistence.Repositories;

public class GiftWriteRepository : IGiftWriteRepository
{
    private readonly AppDbContext _context;

    public GiftWriteRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<long> AddAsync(Gift gift)
    {
        await _context.Gifts.AddAsync(gift);
        await _context.SaveChangesAsync();
        return gift.GiftId;
    }

    public async Task DeleteAsync(long giftId)
    {
         _context.Remove(_context.Gifts.Single(x => x.GiftId == giftId));
         await _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(Gift gift)
    {
        _context.Gifts.Update(gift);
        return _context.SaveChangesAsync();
    }
}