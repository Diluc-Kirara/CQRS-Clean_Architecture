using CQRSVillain.APP.Dtos;
using MediatR;

namespace CQRSVillain.APP.Queries;

public record GetAllVillainsQuery() :IRequest<ICollection<VillainDto>>;
