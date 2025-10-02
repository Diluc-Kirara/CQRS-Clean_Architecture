using CQRSStory.APP.Dtos;
using MediatR;

namespace CQRSStory.APP.Queries;

public record GetAllStorysQuery() :IRequest<ICollection<StoryDto>>;
