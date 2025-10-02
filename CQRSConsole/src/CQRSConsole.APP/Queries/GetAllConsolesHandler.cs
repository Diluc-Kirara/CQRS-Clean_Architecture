using CQRSConsole.APP.Dtos;
using CQRSConsole.APP.Interfaces;
using MediatR;

namespace CQRSConsole.APP.Queries;

public class GetAllConsolesHandler : IRequestHandler<GetAllConsolesQuery, ICollection<ConsoleDto>>
{
    private readonly IConsoleReadRepository _consoleReadRepository;

    public GetAllConsolesHandler(IConsoleReadRepository consoleReadRepository)
    {
        _consoleReadRepository = consoleReadRepository;
    }

    public async Task<ICollection<ConsoleDto>> Handle(GetAllConsolesQuery request, CancellationToken cancellationToken)
    {
        var consoles = await _consoleReadRepository.GetAllAsync();
        var consolesDtos = consoles.Select(p => new ConsoleDto()
        {
            Brand = p.Brand,
            Model = p.Model,
            ReleaseDate = p.ReleaseDate,
            Price = p.Price,
            Storage = p.Storage,
            Color = p.Color,
            Weight = p.Weight,
            Warranty = p.Warranty,
            ControllerIncluded = p.ControllerIncluded,
            Resolution = p.Resolution
}).ToList();
        return consolesDtos;
    }
}