using MediatR;

namespace CQRSToy.APP.Commands;

public record DeleteToyCommand(long id) :IRequest<long>;