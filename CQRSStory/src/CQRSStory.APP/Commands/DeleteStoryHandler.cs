using CQRSStory.APP.Interfaces;
using MediatR;

namespace CQRSStory.APP.Commands;

public class DeleteStoryHandler :IRequestHandler<DeleteStoryCommand, long>
{
    private readonly IStoryWriteRepository _repository;

    public DeleteStoryHandler(IStoryWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(DeleteStoryCommand request, CancellationToken cancellationToken)
    {
         await _repository.DeleteAsync(request.id);
         return request.id;
    }
}