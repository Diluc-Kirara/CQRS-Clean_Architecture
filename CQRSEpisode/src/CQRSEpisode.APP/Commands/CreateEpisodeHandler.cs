using CQRSEpisode.APP.Interfaces;
using CQRSEpisode.Domain.Entities;
using MediatR;

namespace CQRSEpisode.APP.Commands;

public class CreateEpisodeHandler : IRequestHandler<CreateEpisodeCommand, long>
{
    private readonly IEpisodeWriteRepository _repository;

    public CreateEpisodeHandler(IEpisodeWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(CreateEpisodeCommand request, CancellationToken cancellationToken)
    {
        var entity = new Episode
        {
            Title = request.Title,
            Number = request.Number,
            Season = request.Season,
            ShowName = request.ShowName,
            Director = request.Director,
            Writer = request.Writer,
            ReleaseDate = request.ReleaseDate,
            Duration = request.Duration,
            Rating = request.Rating,
            Description = request.Description
        };
        var episodeID = await _repository.AddAsync(entity);
        return episodeID;

    }
}