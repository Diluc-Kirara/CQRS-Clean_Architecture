using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using CQRSConsole.APP.Interfaces;
using CQRSConsole.Domain.Entities;
using MediatR;
using Console = CQRSConsole.Domain.Entities.Console;

namespace CQRSConsole.APP.Commands;

public class CreateConsoleHandler : IRequestHandler<CreateConsoleCommand, long>
{
    private readonly IConsoleWriteRepository _repository;

    public CreateConsoleHandler(IConsoleWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(CreateConsoleCommand request, CancellationToken cancellationToken)
    {
        var entity = new Console
        {
            Brand = request.Brand,
            Model = request.Model,
            ReleaseDate = request.ReleaseDate,
            Price = request.Price,
            Storage = request.Storage,
            Color = request.Color,
            Weight = request.Weight,
            Warranty = request.Warranty,
            ControllerIncluded = request.ControllerIncluded,
            Resolution = request.Resolution
        };
        var consoleID = await  _repository.AddAsync(entity);
        return consoleID;
        
    }
}