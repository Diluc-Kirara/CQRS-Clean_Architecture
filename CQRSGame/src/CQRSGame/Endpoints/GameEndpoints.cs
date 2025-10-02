using CQRSGame.APP.Commands;
using CQRSGame.APP.Dtos;
using CQRSGame.APP.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSGame.Endpoints;


[Route("api/games")]
[ApiController]
public class GameEndpoints
{
     private readonly IMediator _mediator;
     public GameEndpoints(IMediator mediator) => _mediator = mediator;

     [HttpGet]
     public async Task<ICollection<GameDto>> GetAll()
     {
          var query = new GetAllGamesQuery();
          return await _mediator.Send(query);
          
     }

     [HttpPost]
     public async Task<long> Post(CreateGameCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }

     [HttpDelete]
     public async Task<long> Delete(DeleteGameCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }
}