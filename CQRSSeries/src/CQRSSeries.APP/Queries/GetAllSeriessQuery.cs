using CQRSSeries.APP.Dtos;
using MediatR;

namespace CQRSSeries.APP.Queries;

public record GetAllSeriessQuery() :IRequest<ICollection<SeriesDto>>;
