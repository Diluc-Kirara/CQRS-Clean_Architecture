using CQRSGame.APP.Interfaces;
using MediatR;

namespace CQRSGame.APP.Commands;

public class DeleteGameHandler :IRequestHandler<DeleteGameCommand, long>
{
    private readonly IGameWriteRepository _repository;

    public DeleteGameHandler(IGameWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(DeleteGameCommand request, CancellationToken cancellationToken)
    {
         await _repository.DeleteAsync(request.id);
         return request.id;
    }
}