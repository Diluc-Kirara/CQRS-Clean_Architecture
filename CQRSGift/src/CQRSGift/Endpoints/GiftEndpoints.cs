using CQRSGift.APP.Commands;
using CQRSGift.APP.Dtos;
using CQRSGift.APP.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSGift.Endpoints;


[Route("api/gifts")]
[ApiController]
public class GiftEndpoints
{
     private readonly IMediator _mediator;
     public GiftEndpoints(IMediator mediator) => _mediator = mediator;

     [HttpGet]
     public async Task<ICollection<GiftDto>> GetAll()
     {
          var query = new GetAllGiftsQuery();
          return await _mediator.Send(query);
          
     }

     [HttpPost]
     public async Task<long> Post(CreateGiftCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }

     [HttpDelete]
     public async Task<long> Delete(DeleteGiftCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }
}