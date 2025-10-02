using CQRSCharacter.APP.Interfaces;
using MediatR;

namespace CQRSCharacter.APP.Commands;

public class DeleteCharacterHandler :IRequestHandler<DeleteCharacterCommand, long>
{
    private readonly ICharacterWriteRepository _repository;

    public DeleteCharacterHandler(ICharacterWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(DeleteCharacterCommand request, CancellationToken cancellationToken)
    {
         await _repository.DeleteAsync(request.id);
         return request.id;
    }
}