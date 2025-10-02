using MediatR;

namespace CQRSEpisode.APP.Commands;

public record DeleteEpisodeCommand(long id) :IRequest<long>;