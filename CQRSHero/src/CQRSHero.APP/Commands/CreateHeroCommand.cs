using MediatR;

namespace CQRSHero.APP.Commands;

public record CreateHeroCommand(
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