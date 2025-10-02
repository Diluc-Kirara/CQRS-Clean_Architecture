using CQRSStory.Domain.Entities;

namespace CQRSStory.APP.Interfaces;

public interface IStoryWriteRepository
{
    Task<long> AddAsync(Story story);
    Task UpdateAsync(Story story);
    Task DeleteAsync(long storyId);
}