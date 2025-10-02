using CQRSConsole.APP.Commands;
using CQRSConsole.APP.Dtos;
using CQRSConsole.APP.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSConsole.Endpoints;


[Route("api/consoles")]
[ApiController]
public class ConsoleEndpoints
{
     private readonly IMediator _mediator;
     public ConsoleEndpoints(IMediator mediator) => _mediator = mediator;

     [HttpGet]
     public async Task<ICollection<ConsoleDto>> GetAll()
     {
          var query = new GetAllConsolesQuery();
          return await _mediator.Send(query);
          
     }

     [HttpPost]
     public async Task<long> Post(CreateConsoleCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }

     [HttpDelete]
     public async Task<long> Delete(DeleteConsoleCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }
}