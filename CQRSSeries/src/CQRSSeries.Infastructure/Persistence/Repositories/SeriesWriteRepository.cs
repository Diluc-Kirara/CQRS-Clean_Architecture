using CQRSSeries.APP.Interfaces;
using CQRSSeries.Domain.Entities;

namespace CQRSSeries.Infastructure.Persistence.Repositories;

public class SeriesWriteRepository : ISeriesWriteRepository
{
    private readonly AppDbContext _context;

    public SeriesWriteRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<long> AddAsync(Series series)
    {
        await _context.Seriess.AddAsync(series);
        await _context.SaveChangesAsync();
        return series.Id;
    }

    public async Task DeleteAsync(long seriesId)
    {
         _context.Remove(_context.Seriess.Single(x => x.Id == seriesId));
         await _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(Series series)
    {
        _context.Seriess.Update(series);
        return _context.SaveChangesAsync();
    }
}