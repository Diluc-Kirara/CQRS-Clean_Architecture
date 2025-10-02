using MediatR;

namespace CQRSSeries.APP.Commands;

public record DeleteSeriesCommand(long id) :IRequest<long>;