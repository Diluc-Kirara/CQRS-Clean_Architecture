using CQRSGift.APP.Dtos;
using MediatR;

namespace CQRSGift.APP.Queries;

public record GetAllGiftsQuery() :IRequest<ICollection<GiftDto>>;
