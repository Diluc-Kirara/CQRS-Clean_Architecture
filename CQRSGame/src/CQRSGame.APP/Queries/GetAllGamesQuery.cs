using CQRSGame.APP.Dtos;
using MediatR;

namespace CQRSGame.APP.Queries;

public record GetAllGamesQuery() :IRequest<ICollection<GameDto>>;
