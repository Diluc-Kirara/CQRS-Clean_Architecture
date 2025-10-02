using CQRSHero.APP.Commands;
using CQRSHero.APP.Dtos;
using CQRSHero.APP.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSHero.Endpoints;


[Route("api/heros")]
[ApiController]
public class HeroEndpoints
{
     private readonly IMediator _mediator;
     public HeroEndpoints(IMediator mediator) => _mediator = mediator;

     [HttpGet]
     public async Task<ICollection<HeroDto>> GetAll()
     {
          var query = new GetAllHerosQuery();
          return await _mediator.Send(query);
          
     }

     [HttpPost]
     public async Task<long> Post(CreateHeroCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }

     [HttpDelete]
     public async Task<long> Delete(DeleteHeroCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }
}