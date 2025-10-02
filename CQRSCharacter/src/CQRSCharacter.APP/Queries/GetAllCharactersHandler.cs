using CQRSCharacter.APP.Dtos;
using CQRSCharacter.APP.Interfaces;
using MediatR;

namespace CQRSCharacter.APP.Queries;

public class GetAllCharactersHandler : IRequestHandler<GetAllCharactersQuery, ICollection<CharacterDto>>
{
    private readonly ICharacterReadRepository _characterReadRepository;

    public GetAllCharactersHandler(ICharacterReadRepository characterReadRepository)
    {
        _characterReadRepository = characterReadRepository;
    }

    public async Task<ICollection<CharacterDto>> Handle(GetAllCharactersQuery request, CancellationToken cancellationToken)
    {
        var characters = await _characterReadRepository.GetAllAsync();
        var charactersDtos = characters.Select(p=>new CharacterDto()
        {
           
            Name = p.Name,
            Age = p.Age,
            Gender = p.Gender,
            Role = p.Role,
            Story = p.Story,
            Abilities = p.Abilities,
            Weaknesses =  p.Weaknesses,
            Origin = p.Origin,
            Weapon = p.Weapon,
            PowerLevel = p.PowerLevel
        }).ToList();
        return charactersDtos;
    }
}