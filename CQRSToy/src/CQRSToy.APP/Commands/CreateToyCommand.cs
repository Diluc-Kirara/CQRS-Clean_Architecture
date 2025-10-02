using MediatR;

namespace CQRSToy.APP.Commands;

public record CreateToyCommand(
    string Name,
    string Brand,
    string Type,
    decimal Price,
    string AgeGroup,
    string Material,
    string Color,
    double Weight,
    DateTime ReleaseDate,
    string Warranty
) : IRequest<long>;