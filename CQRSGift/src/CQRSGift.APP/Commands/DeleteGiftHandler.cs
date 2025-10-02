using CQRSGift.APP.Interfaces;
using MediatR;

namespace CQRSGift.APP.Commands;

public class DeleteGiftHandler :IRequestHandler<DeleteGiftCommand, long>
{
    private readonly IGiftWriteRepository _repository;

    public DeleteGiftHandler(IGiftWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(DeleteGiftCommand request, CancellationToken cancellationToken)
    {
         await _repository.DeleteAsync(request.id);
         return request.id;
    }
}