using CQRSEpisode.APP.Interfaces;
using MediatR;

namespace CQRSEpisode.APP.Commands;

public class DeleteEpisodeHandler :IRequestHandler<DeleteEpisodeCommand, long>
{
    private readonly IEpisodeWriteRepository _repository;

    public DeleteEpisodeHandler(IEpisodeWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(DeleteEpisodeCommand request, CancellationToken cancellationToken)
    {
         await _repository.DeleteAsync(request.id);
         return request.id;
    }
}