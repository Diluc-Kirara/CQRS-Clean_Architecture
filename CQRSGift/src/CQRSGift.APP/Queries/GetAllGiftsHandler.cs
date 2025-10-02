using CQRSGift.APP.Dtos;
using CQRSGift.APP.Interfaces;
using MediatR;

namespace CQRSGift.APP.Queries;

public class GetAllGiftsHandler : IRequestHandler<GetAllGiftsQuery, ICollection<GiftDto>>
{
    private readonly IGiftReadRepository _giftReadRepository;

    public GetAllGiftsHandler(IGiftReadRepository giftReadRepository)
    {
        _giftReadRepository = giftReadRepository;
    }

    public async Task<ICollection<GiftDto>> Handle(GetAllGiftsQuery request, CancellationToken cancellationToken)
    {
        var gifts = await _giftReadRepository.GetAllAsync();
        var giftsDtos = gifts.Select(p=>new GiftDto()
        {
           
            Name = p.Name,
            Price = p.Price,
            Type = p.Type,
            Occasion = p.Occasion,
            Sender = p.Sender,
            Receiver = p.Receiver,
            DateGiven =  p.DateGiven,
            Notes = p.Notes,
            Store = p.Store,
        }).ToList();
        return giftsDtos;
    }
}