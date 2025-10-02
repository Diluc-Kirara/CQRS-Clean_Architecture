using CQRSConsole.APP.Interfaces;
using MediatR;

namespace CQRSConsole.APP.Commands;

public class DeleteConsoleHandler :IRequestHandler<DeleteConsoleCommand, long>
{
    private readonly IConsoleWriteRepository _repository;

    public DeleteConsoleHandler(IConsoleWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(DeleteConsoleCommand request, CancellationToken cancellationToken)
    {
         await _repository.DeleteAsync(request.id);
         return request.id;
    }
}