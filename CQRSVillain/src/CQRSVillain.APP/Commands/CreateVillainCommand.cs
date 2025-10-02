using MediatR;

namespace CQRSVillain.APP.Commands;

public record CreateVillainCommand(
    string Name,
    string Alias,
    string Power,
    string Weakness,
    string Origin,
    string Team,
    int Age,
    string Gender,
    string Costume,
    string Weapon
) : IRequest<long>;