using CQRSSeries.APP.Commands;
using CQRSSeries.APP.Dtos;
using CQRSSeries.APP.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSSeries.Endpoints;


[Route("api/seriess")]
[ApiController]
public class SeriesEndpoints
{
     private readonly IMediator _mediator;
     public SeriesEndpoints(IMediator mediator) => _mediator = mediator;

     [HttpGet]
     public async Task<ICollection<SeriesDto>> GetAll()
     {
          var query = new GetAllSeriessQuery();
          return await _mediator.Send(query);
          
     }

     [HttpPost]
     public async Task<long> Post(CreateSeriesCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }

     [HttpDelete]
     public async Task<long> Delete(DeleteSeriesCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }
}