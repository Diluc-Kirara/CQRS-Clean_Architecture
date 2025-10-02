using CQRSToy.Domain.Entities;

namespace CQRSToy.APP.Interfaces;

public interface IToyWriteRepository
{
    Task<long> AddAsync(Toy toy);
    Task UpdateAsync(Toy toy);
    Task DeleteAsync(long toyId);
}