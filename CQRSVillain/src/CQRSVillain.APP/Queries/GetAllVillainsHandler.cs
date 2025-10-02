using System.Reflection;
using System.Xml.Linq;
using CQRSVillain.APP.Dtos;
using CQRSVillain.APP.Interfaces;
using MediatR;

namespace CQRSVillain.APP.Queries;

public class GetAllVillainsHandler : IRequestHandler<GetAllVillainsQuery, ICollection<VillainDto>>
{
    private readonly IVillainReadRepository _villainReadRepository;

    public GetAllVillainsHandler(IVillainReadRepository villainReadRepository)
    {
        _villainReadRepository = villainReadRepository;
    }

    public async Task<ICollection<VillainDto>> Handle(GetAllVillainsQuery request, CancellationToken cancellationToken)
    {
        var villains = await _villainReadRepository.GetAllAsync();
        var villainsDtos = villains.Select(p=>new VillainDto()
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
        return villainsDtos;
    }
}