using CQRSToy.APP.Interfaces;
using MediatR;

namespace CQRSToy.APP.Commands;

public class DeleteToyHandler :IRequestHandler<DeleteToyCommand, long>
{
    private readonly IToyWriteRepository _repository;

    public DeleteToyHandler(IToyWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(DeleteToyCommand request, CancellationToken cancellationToken)
    {
         await _repository.DeleteAsync(request.id);
         return request.id;
    }
}