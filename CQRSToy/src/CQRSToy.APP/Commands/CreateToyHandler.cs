using System.Diagnostics;
using System.Drawing;
using System.Xml.Linq;
using CQRSToy.APP.Interfaces;
using CQRSToy.Domain.Entities;
using MediatR;

namespace CQRSToy.APP.Commands;

public class CreateToyHandler : IRequestHandler<CreateToyCommand, long>
{
    private readonly IToyWriteRepository _repository;

    public CreateToyHandler(IToyWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(CreateToyCommand request, CancellationToken cancellationToken)
    {
        var entity = new Toy
        {
            Name = request.Name,
            Brand = request.Brand,
            Type = request.Type,
            Price = request.Price,
            AgeGroup = request.AgeGroup,
            Material = request.Material,
            Color = request.Color,
            Weight = request.Weight,
            ReleaseDate = request.ReleaseDate,
            Warranty = request.Warranty
        };
        var toyID = await  _repository.AddAsync(entity);
        return toyID;
        
    }
}