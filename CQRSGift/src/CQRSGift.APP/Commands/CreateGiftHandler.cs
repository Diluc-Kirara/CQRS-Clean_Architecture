using CQRSGift.APP.Interfaces;
using CQRSGift.Domain.Entities;
using MediatR;

namespace CQRSGift.APP.Commands;

public class CreateGiftHandler : IRequestHandler<CreateGiftCommand, long>
{
    private readonly IGiftWriteRepository _repository;

    public CreateGiftHandler(IGiftWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(CreateGiftCommand request, CancellationToken cancellationToken)
    {
        var entity = new Gift
        {
            Name = request.Name,
            Price = request.Price,
            Type = request.Type,
            Occasion = request.Occasion,
            Sender = request.Sender,
            Receiver = request.Receiver,
            DateGiven = request.DateGiven,
            Notes = request.Notes,
            Store = request.Store,
        };
        var giftID = await  _repository.AddAsync(entity);
        return giftID;
        
    }
}