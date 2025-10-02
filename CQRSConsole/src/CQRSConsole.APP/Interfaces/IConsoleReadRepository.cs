using CQRSConsole.Domain.Entities;
using Console = CQRSConsole.Domain.Entities.Console;

namespace CQRSConsole.APP.Interfaces;

public interface IConsoleReadRepository
{
    Task<Console?> GetByIdAsync(long id);
    Task<List<Console>> GetAllAsync();
}