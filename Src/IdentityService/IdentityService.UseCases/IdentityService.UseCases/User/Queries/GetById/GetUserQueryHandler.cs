using IdentityService.Entities;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.UserQueries.GetById;

public class GetUserQueryHandler(IRepositoryBase<User, Guid> repository) : IRequestHandler<GetUserQuery, Entities.User>
{
    public async Task<Entities.User> Handle(GetUserQuery request)
    {
        return await repository.GetById(request.UserId);
    }
}