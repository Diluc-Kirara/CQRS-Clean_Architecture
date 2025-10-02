using CQRSEpisode.Domain.Entities;

namespace CQRSEpisode.APP.Interfaces;

public interface IEpisodeWriteRepository
{
    Task<long> AddAsync(Episode episode);
    Task UpdateAsync(Episode episode);
    Task DeleteAsync(long episodeId);
}