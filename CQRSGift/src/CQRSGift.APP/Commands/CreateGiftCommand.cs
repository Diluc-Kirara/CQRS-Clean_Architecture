using MediatR;

namespace CQRSGift.APP.Commands;

public record CreateGiftCommand(
    string Name,
    decimal Price,
    string Type,
    string Occasion,
    string Sender,
    string Receiver,
    DateTime DateGiven,
    string Notes,
    string Store
) : IRequest<long>;