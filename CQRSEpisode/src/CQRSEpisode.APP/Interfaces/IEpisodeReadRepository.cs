using CQRSEpisode.Domain.Entities;

namespace CQRSEpisode.APP.Interfaces;

public interface IEpisodeReadRepository
{
    Task<Episode?> GetByIdAsync(long id);
    Task<List<Episode>> GetAllAsync();
}