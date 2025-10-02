using CQRSGame.Domain.Entities;

namespace CQRSGame.APP.Interfaces;

public interface IGameWriteRepository
{
    Task<long> AddAsync(Game game);
    Task UpdateAsync(Game game);
    Task DeleteAsync(long gameId);
}