using IdentityService.Entities;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.UserQueries.GetByUserName;

public class GetByUserNameQueryHandler(IRepositoryBase<User, Guid> repository) : IRequestHandler<GetByUserNameUserQuery, User?>
{
    public async Task<User?> Handle(GetByUserNameUserQuery request)
    {
        var x = await repository.Get(new UserQuery() { Filter = u => u.UserName == request.UserName, Limit = 1000 });
        return x.SingleOrDefault();
    }
}