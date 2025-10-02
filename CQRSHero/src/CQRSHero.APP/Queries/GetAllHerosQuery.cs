using CQRSHero.APP.Dtos;
using MediatR;

namespace CQRSHero.APP.Queries;

public record GetAllHerosQuery() :IRequest<ICollection<HeroDto>>;
