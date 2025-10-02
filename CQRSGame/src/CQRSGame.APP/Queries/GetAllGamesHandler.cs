using System.Diagnostics;
using CQRSGame.APP.Dtos;
using CQRSGame.APP.Interfaces;
using MediatR;

namespace CQRSGame.APP.Queries;

public class GetAllGamesHandler : IRequestHandler<GetAllGamesQuery, ICollection<GameDto>>
{
    private readonly IGameReadRepository _gameReadRepository;

    public GetAllGamesHandler(IGameReadRepository gameReadRepository)
    {
        _gameReadRepository = gameReadRepository;
    }

    public async Task<ICollection<GameDto>> Handle(GetAllGamesQuery request, CancellationToken cancellationToken)
    {
        var games = await _gameReadRepository.GetAllAsync();
        var gamesDtos = games.Select(p=>new GameDto()
        {

            Title = p.Title,
            Genre = p.Genre,
            Platform = p.Platform,
            ReleaseDate = p.ReleaseDate,
            Developer = p.Developer,
            Publisher = p.Publisher,
            Price = p.Price,
            Rating = p.Rating,
            Mode = p.Mode,
            Language = p.Language
        }).ToList();
        return gamesDtos;
    }
}