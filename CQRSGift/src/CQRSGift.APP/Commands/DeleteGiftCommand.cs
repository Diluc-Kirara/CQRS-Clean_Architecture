using MediatR;

namespace CQRSGift.APP.Commands;

public record DeleteGiftCommand(long id) :IRequest<long>;