using CQRSSeries.Domain.Entities;

namespace CQRSSeries.APP.Interfaces;

public interface ISeriesWriteRepository
{
    Task<long> AddAsync(Series series);
    Task UpdateAsync(Series series);
    Task DeleteAsync(long seriesId);
}