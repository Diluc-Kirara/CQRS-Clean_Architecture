using CQRSEpisode.APP.Dtos;
using MediatR;

namespace CQRSEpisode.APP.Queries;

public record GetAllEpisodesQuery() :IRequest<ICollection<EpisodeDto>>;
