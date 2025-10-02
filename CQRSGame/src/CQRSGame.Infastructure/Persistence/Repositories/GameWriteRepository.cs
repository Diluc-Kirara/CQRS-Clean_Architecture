using CQRSGame.APP.Interfaces;
using CQRSGame.Domain.Entities;

namespace CQRSGame.Infastructure.Persistence.Repositories;

public class GameWriteRepository : IGameWriteRepository
{
    private readonly AppDbContext _context;

    public GameWriteRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<long> AddAsync(Game game)
    {
        await _context.Games.AddAsync(game);
        await _context.SaveChangesAsync();
        return game.Id;
    }

    public async Task DeleteAsync(long gameId)
    {
         _context.Remove(_context.Games.Single(x => x.Id == gameId));
         await _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(Game game)
    {
        _context.Games.Update(game);
        return _context.SaveChangesAsync();
    }
}