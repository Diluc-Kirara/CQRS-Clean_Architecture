using CQRSConsole.Domain.Entities;

namespace CQRSConsole.APP.Interfaces;

public interface IConsoleWriteRepository
{
    Task<long> AddAsync(Domain.Entities.Console console);
    Task UpdateAsync(Domain.Entities.Console console);
    Task DeleteAsync(long consoleId);
}