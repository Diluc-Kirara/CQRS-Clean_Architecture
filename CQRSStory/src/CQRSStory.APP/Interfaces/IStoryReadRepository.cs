using CQRSStory.Domain.Entities;

namespace CQRSStory.APP.Interfaces;

public interface IStoryReadRepository
{
    Task<Story?> GetByIdAsync(long id);
    Task<List<Story>> GetAllAsync();
}