using System.Reflection;
using System.Xml.Linq;
using CQRSHero.APP.Dtos;
using CQRSHero.APP.Interfaces;
using MediatR;

namespace CQRSHero.APP.Queries;

public class GetAllHerosHandler : IRequestHandler<GetAllHerosQuery, ICollection<HeroDto>>
{
    private readonly IHeroReadRepository _heroReadRepository;

    public GetAllHerosHandler(IHeroReadRepository heroReadRepository)
    {
        _heroReadRepository = heroReadRepository;
    }

    public async Task<ICollection<HeroDto>> Handle(GetAllHerosQuery request, CancellationToken cancellationToken)
    {
        var heros = await _heroReadRepository.GetAllAsync();
        var herosDtos = heros.Select(p=>new HeroDto()
        {

            Name = p.Name,
            Alias = p.Alias,
            Power = p.Power,
            Weakness = p.Weakness,
            Origin = p.Origin,
            Team = p.Team,
            Age = p.Age,
            Gender = p.Gender,
            Costume = p.Costume,
            Weapon = p.Weapon
        }).ToList();
        return herosDtos;
    }
}