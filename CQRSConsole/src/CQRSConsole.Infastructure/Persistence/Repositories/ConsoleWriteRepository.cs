using CQRSConsole.APP.Interfaces;
using CQRSConsole.Domain.Entities;
using Console = CQRSConsole.Domain.Entities.Console;

namespace CQRSConsole.Infastructure.Persistence.Repositories;

public class ConsoleWriteRepository : IConsoleWriteRepository
{
    private readonly AppDbContext _context;

    public ConsoleWriteRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<long> AddAsync(Console console)
    {
        await _context.Consoles.AddAsync(console);
        await _context.SaveChangesAsync();
        return console.Id;
    }

    public async Task DeleteAsync(long consoleId)
    {
         _context.Remove(_context.Consoles.Single(x => x.Id == consoleId));
         await _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(Console console)
    {
        _context.Consoles.Update(console);
        return _context.SaveChangesAsync();
    }
}