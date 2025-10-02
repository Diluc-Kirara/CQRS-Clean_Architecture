using CQRSStory.APP.Dtos;
using CQRSStory.APP.Interfaces;
using MediatR;

namespace CQRSStory.APP.Queries;

public class GetAllStorysHandler : IRequestHandler<GetAllStorysQuery, ICollection<StoryDto>>
{
    private readonly IStoryReadRepository _storyReadRepository;

    public GetAllStorysHandler(IStoryReadRepository storyReadRepository)
    {
        _storyReadRepository = storyReadRepository;
    }

    public async Task<ICollection<StoryDto>> Handle(GetAllStorysQuery request, CancellationToken cancellationToken)
    {
        var storys = await _storyReadRepository.GetAllAsync();
        var storysDtos = storys.Select(p=>new StoryDto()
        {

            Title = p.Title,
            Author = p.Author,
            Genre = p.Genre,
            Language = p.Language,
            CharactersCount = p.CharactersCount,
            Chapters = p.Chapters,
            PublishedDate = p.PublishedDate,
            Summary = p.Summary,
            Rating = p.Rating,
            Type = p.Type
        }).ToList();
        return storysDtos;
    }
}