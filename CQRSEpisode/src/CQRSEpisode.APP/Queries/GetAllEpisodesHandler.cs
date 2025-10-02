using System.IO;
using CQRSEpisode.APP.Dtos;
using CQRSEpisode.APP.Interfaces;
using MediatR;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CQRSEpisode.APP.Queries;

public class GetAllEpisodesHandler : IRequestHandler<GetAllEpisodesQuery, ICollection<EpisodeDto>>
{
    private readonly IEpisodeReadRepository _episodeReadRepository;

    public GetAllEpisodesHandler(IEpisodeReadRepository episodeReadRepository)
    {
        _episodeReadRepository = episodeReadRepository;
    }

    public async Task<ICollection<EpisodeDto>> Handle(GetAllEpisodesQuery request, CancellationToken cancellationToken)
    {
        var episodes = await _episodeReadRepository.GetAllAsync();
        var episodesDtos = episodes.Select(p=>new EpisodeDto()
        {

            Title = p.Title,
            Number = p.Number,
            Season = p.Season,
            ShowName = p.ShowName,
            Director = p.Director,
            Writer = p.Writer,
            ReleaseDate = p.ReleaseDate,
            Duration = p.Duration,
            Rating = p.Rating,
            Description = p.Description
        }).ToList();
        return episodesDtos;
    }
}