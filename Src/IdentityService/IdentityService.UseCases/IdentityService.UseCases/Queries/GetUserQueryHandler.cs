using IdentityService.Entities.Entites;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatRInterfaces;

namespace IdentityService.UseCases.Queries;

public class GetUserQueryHandler(IRepositoryBase<User, Guid> repository) : IRequestHandler<GetUserQuery, User>
{
    public async Task<User> Handle(GetUserQuery request)
    {
        return await repository.GetById(request.UserId);
    }
}