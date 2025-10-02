using MediatR;

namespace CQRSSeries.APP.Commands;

public record CreateSeriesCommand(
    string Title,
    string Genre,
    int SeasonsCount,
    int EpisodesCount,
    string Director,
    string Writer,
    DateTime ReleaseDate,
    string Language,
    double Rating,
    string Country
) : IRequest<long>;