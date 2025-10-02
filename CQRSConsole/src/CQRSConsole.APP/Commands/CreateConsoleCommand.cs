using MediatR;

namespace CQRSConsole.APP.Commands;

public record CreateConsoleCommand(
    string Brand,
    string Model,
    DateTime ReleaseDate,
    decimal Price,
    string Storage,
    string Color,
    double Weight,
    string Warranty,
    bool ControllerIncluded,
    string Resolution
) : IRequest<long>;