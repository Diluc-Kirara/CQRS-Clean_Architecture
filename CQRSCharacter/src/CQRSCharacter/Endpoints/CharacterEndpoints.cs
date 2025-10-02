using CQRSCharacter.APP.Commands;
using CQRSCharacter.APP.Dtos;
using CQRSCharacter.APP.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSCharacter.Endpoints;


[Route("api/characters")]
[ApiController]
public class CharacterEndpoints
{
     private readonly IMediator _mediator;
     public CharacterEndpoints(IMediator mediator) => _mediator = mediator;

     [HttpGet]
     public async Task<ICollection<CharacterDto>> GetAll()
     {
          var query = new GetAllCharactersQuery();
          return await _mediator.Send(query);
          
     }

     [HttpPost]
     public async Task<long> Post(CreateCharacterCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }

     [HttpDelete]
     public async Task<long> Delete(DeleteCharacterCommand command)
     {
          var result = await _mediator.Send(command);
          return result;
     }
}