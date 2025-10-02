using System.Diagnostics;
using System.Drawing;
using System.Xml.Linq;
using CQRSToy.APP.Dtos;
using CQRSToy.APP.Interfaces;
using MediatR;

namespace CQRSToy.APP.Queries;

public class GetAllToysHandler : IRequestHandler<GetAllToysQuery, ICollection<ToyDto>>
{
    private readonly IToyReadRepository _toyReadRepository;

    public GetAllToysHandler(IToyReadRepository toyReadRepository)
    {
        _toyReadRepository = toyReadRepository;
    }

    public async Task<ICollection<ToyDto>> Handle(GetAllToysQuery request, CancellationToken cancellationToken)
    {
        var toys = await _toyReadRepository.GetAllAsync();
        var toysDtos = toys.Select(p=>new ToyDto()
        {
            Name = p.Name,
            Brand = p.Brand,
            Type = p.Type,
            Price = p.Price,
            AgeGroup = p.AgeGroup,
            Material = p.Material,
            Color = p.Color,
            Weight = p.Weight,
            ReleaseDate = p.ReleaseDate,
            Warranty = p.Warranty
        }).ToList();
        return toysDtos;
    }
}