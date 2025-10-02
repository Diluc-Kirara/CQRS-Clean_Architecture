using CQRSVillain.APP.Interfaces;
using MediatR;

namespace CQRSVillain.APP.Commands;

public class DeleteVillainHandler :IRequestHandler<DeleteVillainCommand, long>
{
    private readonly IVillainWriteRepository _repository;

    public DeleteVillainHandler(IVillainWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(DeleteVillainCommand request, CancellationToken cancellationToken)
    {
         await _repository.DeleteAsync(request.id);
         return request.id;
    }
}