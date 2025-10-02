using CQRSSeries.Domain.Entities;

namespace CQRSSeries.APP.Interfaces;

public interface ISeriesReadRepository
{
    Task<Series?> GetByIdAsync(long id);
    Task<List<Series>> GetAllAsync();
}