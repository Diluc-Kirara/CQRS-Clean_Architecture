using CQRSConsole.APP.Dtos;
using MediatR;

namespace CQRSConsole.APP.Queries;

public record GetAllConsolesQuery() :IRequest<ICollection<ConsoleDto>>;
