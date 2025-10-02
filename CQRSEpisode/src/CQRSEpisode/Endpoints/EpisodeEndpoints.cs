using CQRSEpisode.APP.Commands;
using CQRSEpisode.APP.Dtos;
using CQRSEpisode.APP.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSEpisode.Endpoints;


[Route("api/episodes")]
[ApiController]
public class EpisodeEndpoints
{
     private readonly IMediator _mediator;
     public EpisodeEndpoints(IMediator mediator) => _mediator = mediator;

     [HttpGet]
     public async Task<ICollection<EpisodeDto>> GetAll()
     {
          var query = new GetAllEpisodesQuery();
          return await _mediator.Send(query);
          
     }

     [HttpPost]
     public async Task<long> Post(CreateEpisodeCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }

     [HttpDelete]
     public async Task<long> Delete(DeleteEpisodeCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }
}