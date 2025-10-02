using CQRSToy.APP.Interfaces;
using CQRSToy.Domain.Entities;

namespace CQRSToy.Infastructure.Persistence.Repositories;

public class ToyWriteRepository : IToyWriteRepository
{
    private readonly AppDbContext _context;

    public ToyWriteRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<long> AddAsync(Toy toy)
    {
        await _context.Toys.AddAsync(toy);
        await _context.SaveChangesAsync();
        return toy.Id;
    }

    public async Task DeleteAsync(long toyId)
    {
         _context.Remove(_context.Toys.Single(x => x.Id == toyId));
         await _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(Toy toy)
    {
        _context.Toys.Update(toy);
        return _context.SaveChangesAsync();
    }
}