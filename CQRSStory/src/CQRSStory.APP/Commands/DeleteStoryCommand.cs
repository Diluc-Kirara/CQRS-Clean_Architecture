using MediatR;

namespace CQRSStory.APP.Commands;

public record DeleteStoryCommand(long id) :IRequest<long>;