using CQRSGame.Domain.Entities;

namespace CQRSGame.APP.Interfaces;

public interface IGameReadRepository
{
    Task<Game?> GetByIdAsync(long id);
    Task<List<Game>> GetAllAsync();
}