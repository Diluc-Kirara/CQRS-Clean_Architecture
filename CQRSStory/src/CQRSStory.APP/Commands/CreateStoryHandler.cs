using CQRSStory.APP.Interfaces;
using CQRSStory.Domain.Entities;
using MediatR;

namespace CQRSStory.APP.Commands;

public class CreateStoryHandler : IRequestHandler<CreateStoryCommand, long>
{
    private readonly IStoryWriteRepository _repository;

    public CreateStoryHandler(IStoryWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(CreateStoryCommand request, CancellationToken cancellationToken)
    {
        var entity = new Story
        {
            Title = request.Title,
            Author = request.Author,
            Genre = request.Genre,
            Language = request.Language,
            CharactersCount = request.CharactersCount,
            Chapters = request.Chapters,
            PublishedDate = request.PublishedDate,
            Summary = request.Summary,
            Rating = request.Rating,
            Type = request.Type
        };
        var storyID = await  _repository.AddAsync(entity);
        return storyID;
        
    }
}