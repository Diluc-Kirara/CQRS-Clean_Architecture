using CQRSHero.APP.Interfaces;
using CQRSHero.Domain.Entities;
using MediatR;

namespace CQRSHero.APP.Commands;

public class CreateHeroHandler : IRequestHandler<CreateHeroCommand, long>
{
    private readonly IHeroWriteRepository _repository;

    public CreateHeroHandler(IHeroWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(CreateHeroCommand request, CancellationToken cancellationToken)
    {
        var entity = new Hero
        {
            Name = request.Name,
            Alias = request.Alias,
            Power = request.Power,
            Weakness = request.Weakness,
            Origin = request.Origin,
            Team = request.Team,
            Age = request.Age,
            Gender = request.Gender,
            Costume = request.Costume,
            Weapon = request.Weapon
        };
        var heroID = await _repository.AddAsync(entity);
        return heroID;

    }
}