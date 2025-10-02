using System.Diagnostics.Metrics;
using System.IO;
using CQRSSeries.APP.Interfaces;
using CQRSSeries.Domain.Entities;
using MediatR;

namespace CQRSSeries.APP.Commands;

public class CreateSeriesHandler : IRequestHandler<CreateSeriesCommand, long>
{
    private readonly ISeriesWriteRepository _repository;

    public CreateSeriesHandler(ISeriesWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(CreateSeriesCommand request, CancellationToken cancellationToken)
    {
        var entity = new Series
        {
            Title = request.Title,
            Genre = request.Genre,
            SeasonsCount = request.SeasonsCount,
            EpisodesCount = request.EpisodesCount,
            Director = request.Director,
            Writer = request.Writer,
            ReleaseDate = request.ReleaseDate,
            Language = request.Language,
            Rating = request.Rating,
            Country = request.Country
        };
        var seriesID = await  _repository.AddAsync(entity);
        return seriesID;
        
    }
}