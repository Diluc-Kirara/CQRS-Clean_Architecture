using CQRSToy.APP.Dtos;
using MediatR;

namespace CQRSToy.APP.Queries;

public record GetAllToysQuery() :IRequest<ICollection<ToyDto>>;
