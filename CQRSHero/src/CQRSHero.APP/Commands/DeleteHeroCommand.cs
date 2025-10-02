using MediatR;

namespace CQRSHero.APP.Commands;

public record DeleteHeroCommand(long id) :IRequest<long>;