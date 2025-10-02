using MediatR;

namespace CQRSVillain.APP.Commands;

public record DeleteVillainCommand(long id) :IRequest<long>;