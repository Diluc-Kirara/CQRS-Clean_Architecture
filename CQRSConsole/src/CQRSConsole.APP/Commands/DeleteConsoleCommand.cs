using MediatR;

namespace CQRSConsole.APP.Commands;

public record DeleteConsoleCommand(long id) :IRequest<long>;