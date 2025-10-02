using System.Diagnostics.Metrics;
using System.IO;
using CQRSSeries.APP.Dtos;
using CQRSSeries.APP.Interfaces;
using MediatR;

namespace CQRSSeries.APP.Queries;

public class GetAllSeriessHandler : IRequestHandler<GetAllSeriessQuery, ICollection<SeriesDto>>
{
    private readonly ISeriesReadRepository _seriesReadRepository;

    public GetAllSeriessHandler(ISeriesReadRepository seriesReadRepository)
    {
        _seriesReadRepository = seriesReadRepository;
    }

    public async Task<ICollection<SeriesDto>> Handle(GetAllSeriessQuery request, CancellationToken cancellationToken)
    {
        var seriess = await _seriesReadRepository.GetAllAsync();
        var seriessDtos = seriess.Select(p=>new SeriesDto()
        {

            Title = p.Title,
            Genre = p.Genre,
            SeasonsCount = p.SeasonsCount,
            EpisodesCount = p.EpisodesCount,
            Director = p.Director,
            Writer = p.Writer,
            ReleaseDate = p.ReleaseDate,
            Language = p.Language,
            Rating = p.Rating,
            Country = p.Country
        }).ToList();
        return seriessDtos;
    }
}