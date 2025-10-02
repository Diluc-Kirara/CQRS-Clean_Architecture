using CQRSVillain.APP.Commands;
using CQRSVillain.APP.Dtos;
using CQRSVillain.APP.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSVillain.Endpoints;


[Route("api/villains")]
[ApiController]
public class VillainEndpoints
{
     private readonly IMediator _mediator;
     public VillainEndpoints(IMediator mediator) => _mediator = mediator;

     [HttpGet]
     public async Task<ICollection<VillainDto>> GetAll()
     {
          var query = new GetAllVillainsQuery();
          return await _mediator.Send(query);
          
     }

     [HttpPost]
     public async Task<long> Post(CreateVillainCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }

     [HttpDelete]
     public async Task<long> Delete(DeleteVillainCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }
}