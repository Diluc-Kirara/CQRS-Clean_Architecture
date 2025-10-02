using CQRSCharacter.APP.Dtos;
using MediatR;

namespace CQRSCharacter.APP.Queries;

public record GetAllCharactersQuery() :IRequest<ICollection<CharacterDto>>;
