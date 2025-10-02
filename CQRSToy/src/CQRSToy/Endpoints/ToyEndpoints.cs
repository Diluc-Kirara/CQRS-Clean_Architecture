using CQRSToy.APP.Commands;
using CQRSToy.APP.Dtos;
using CQRSToy.APP.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSToy.Endpoints;


[Route("api/toys")]
[ApiController]
public class ToyEndpoints
{
     private readonly IMediator _mediator;
     public ToyEndpoints(IMediator mediator) => _mediator = mediator;

     [HttpGet]
     public async Task<ICollection<ToyDto>> GetAll()
     {
          var query = new GetAllToysQuery();
          return await _mediator.Send(query);
          
     }

     [HttpPost]
     public async Task<long> Post(CreateToyCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }

     [HttpDelete]
     public async Task<long> Delete(DeleteToyCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }
}