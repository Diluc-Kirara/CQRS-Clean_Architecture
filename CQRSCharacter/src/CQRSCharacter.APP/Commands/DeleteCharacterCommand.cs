using MediatR;

namespace CQRSCharacter.APP.Commands;

public record DeleteCharacterCommand(long id) :IRequest<long>;