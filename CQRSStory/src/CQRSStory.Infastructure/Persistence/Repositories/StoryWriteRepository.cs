using CQRSStory.APP.Interfaces;
using CQRSStory.Domain.Entities;

namespace CQRSStory.Infastructure.Persistence.Repositories;

public class StoryWriteRepository : IStoryWriteRepository
{
    private readonly AppDbContext _context;

    public StoryWriteRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<long> AddAsync(Story story)
    {
        await _context.Storys.AddAsync(story);
        await _context.SaveChangesAsync();
        return story.Id;
    }

    public async Task DeleteAsync(long storyId)
    {
         _context.Remove(_context.Storys.Single(x => x.Id == storyId));
         await _context.SaveChangesAsync(); 
    }

    public Task UpdateAsync(Story story)
    {
        _context.Storys.Update(story);
        return _context.SaveChangesAsync();
    }
}