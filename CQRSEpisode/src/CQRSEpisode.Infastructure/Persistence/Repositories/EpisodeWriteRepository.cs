using CQRSEpisode.APP.Interfaces;
using CQRSEpisode.Domain.Entities;

namespace CQRSEpisode.Infastructure.Persistence.Repositories;

public class EpisodeWriteRepository : IEpisodeWriteRepository
{
    private readonly AppDbContext _context;

    public EpisodeWriteRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<long> AddAsync(Episode episode)
    {
        await _context.Episodes.AddAsync(episode);
        await _context.SaveChangesAsync();
        return episode.Id;
    }

    public async Task DeleteAsync(long episodeId)
    {
         _context.Remove(_context.Episodes.Single(x => x.Id == episodeId));
         await _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(Episode episode)
    {
        _context.Episodes.Update(episode);
        return _context.SaveChangesAsync();
    }
}