using MediatR;

namespace CQRSCharacter.APP.Commands;

public record CreateCharacterCommand(
    string Name,
    int Age,
    string Gender,
    string Role,
    string Story,
    string Abilities,
    string Weaknesses,
    string Origin,
    string Weapon,
    int PowerLevel
) : IRequest<long>;