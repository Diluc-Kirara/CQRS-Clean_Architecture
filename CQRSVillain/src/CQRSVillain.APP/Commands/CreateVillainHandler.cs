using System.Reflection;
using System.Xml.Linq;
using CQRSVillain.APP.Interfaces;
using CQRSVillain.Domain.Entities;
using MediatR;

namespace CQRSVillain.APP.Commands;

public class CreateVillainHandler : IRequestHandler<CreateVillainCommand, long>
{
    private readonly IVillainWriteRepository _repository;

    public CreateVillainHandler(IVillainWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(CreateVillainCommand request, CancellationToken cancellationToken)
    {
        var entity = new Villain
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
        var villainID = await  _repository.AddAsync(entity);
        return villainID;
        
    }
}