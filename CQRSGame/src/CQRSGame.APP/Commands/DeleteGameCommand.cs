using MediatR;

namespace CQRSGame.APP.Commands;

public record DeleteGameCommand(long id) :IRequest<long>;