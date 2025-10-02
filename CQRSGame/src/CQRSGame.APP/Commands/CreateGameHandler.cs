using System.Diagnostics;
using CQRSGame.APP.Interfaces;
using CQRSGame.Domain.Entities;
using MediatR;

namespace CQRSGame.APP.Commands;

public class CreateGameHandler : IRequestHandler<CreateGameCommand, long>
{
    private readonly IGameWriteRepository _repository;

    public CreateGameHandler(IGameWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(CreateGameCommand request, CancellationToken cancellationToken)
    {
        var entity = new Game
        {
            Title = request.Title,
            Genre = request.Genre,
            Platform = request.Platform,
            ReleaseDate = request.ReleaseDate,
            Developer = request.Developer,
            Publisher = request.Publisher,
            Price = request.Price,
            Rating = request.Rating,
            Mode = request.Mode,
           Language = request.Language
        };
        var gameID = await  _repository.AddAsync(entity);
        return gameID;
        
    }
}