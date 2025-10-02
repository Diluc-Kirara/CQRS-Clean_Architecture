using CQRSStory.APP.Commands;
using CQRSStory.APP.Dtos;
using CQRSStory.APP.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSStory.Endpoints;


[Route("api/storys")]
[ApiController]
public class StoryEndpoints
{
     private readonly IMediator _mediator;
     public StoryEndpoints(IMediator mediator) => _mediator = mediator;

     [HttpGet]
     public async Task<ICollection<StoryDto>> GetAll()
     {
          var query = new GetAllStorysQuery();
          return await _mediator.Send(query);
          
     }

     [HttpPost]
     public async Task<long> Post(CreateStoryCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }

     [HttpDelete]
     public async Task<long> Delete(DeleteStoryCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }
}