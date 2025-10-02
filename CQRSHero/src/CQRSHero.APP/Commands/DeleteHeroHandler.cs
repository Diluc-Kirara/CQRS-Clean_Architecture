using CQRSHero.APP.Interfaces;
using MediatR;

namespace CQRSHero.APP.Commands;

public class DeleteHeroHandler :IRequestHandler<DeleteHeroCommand, long>
{
    private readonly IHeroWriteRepository _repository;

    public DeleteHeroHandler(IHeroWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<long> Handle(DeleteHeroCommand request, CancellationToken cancellationToken)
    {
         await _repository.DeleteAsync(request.id);
         return request.id;
    }
}