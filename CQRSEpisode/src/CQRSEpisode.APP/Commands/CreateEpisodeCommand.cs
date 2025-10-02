using MediatR;

namespace CQRSEpisode.APP.Commands;

public record CreateEpisodeCommand(
    string Title,
    int Number,
    int Season,
    string ShowName,
    string Director,
    string Writer,
    DateTime ReleaseDate,
    string Duration,
    double Rating,
    string Description
) : IRequest<long>;