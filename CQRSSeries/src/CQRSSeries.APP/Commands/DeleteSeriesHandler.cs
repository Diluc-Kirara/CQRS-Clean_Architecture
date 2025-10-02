using CQRSSeries.APP.Interfaces;
using MediatR;

namespace CQRSSeries.APP.Commands;

public class DeleteSeriesHandler :IRequestHandler<DeleteSeriesCommand, long>
{
    private readonly ISeriesWriteRepository _repository;

    public DeleteSeriesHandler(ISeriesWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(DeleteSeriesCommand request, CancellationToken cancellationToken)
    {
         await _repository.DeleteAsync(request.id);
         return request.id;
    }
}