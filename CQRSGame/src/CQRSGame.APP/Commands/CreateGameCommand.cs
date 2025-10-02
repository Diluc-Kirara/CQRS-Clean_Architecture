using MediatR;

namespace CQRSGame.APP.Commands;

public record CreateGameCommand(
    string Title,
    string Genre,
    string Platform,
    DateTime ReleaseDate,
    string Developer,
    string Publisher,
    decimal Price,
    double Rating,
    string Mode,
    string Language
) : IRequest<long>;