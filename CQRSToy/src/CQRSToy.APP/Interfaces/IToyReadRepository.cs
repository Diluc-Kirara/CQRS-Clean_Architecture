using CQRSToy.Domain.Entities;

namespace CQRSToy.APP.Interfaces;

public interface IToyReadRepository
{
    Task<Toy?> GetByIdAsync(long id);
    Task<List<Toy>> GetAllAsync();
}