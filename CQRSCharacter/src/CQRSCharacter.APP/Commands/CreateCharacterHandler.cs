using CQRSCharacter.APP.Interfaces;
using CQRSCharacter.Domain.Entities;
using MediatR;

namespace CQRSCharacter.APP.Commands;

public class CreateCharacterHandler : IRequestHandler<CreateCharacterCommand, long>
{
    private readonly ICharacterWriteRepository _repository;

    public CreateCharacterHandler(ICharacterWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(CreateCharacterCommand request, CancellationToken cancellationToken)
    {
        var entity = new Character
        {
            Name = request.Name,
            Age = request.Age,
            Gender = request.Gender,
            Role = request.Role,
            Story = request.Story,
            Abilities = request.Abilities,
            Weaknesses = request.Weaknesses,
            Origin = request.Origin,
            Weapon = request.Weapon,
            PowerLevel = request.PowerLevel
        };
        var characterID = await  _repository.AddAsync(entity);
        return characterID;
        
    }
}