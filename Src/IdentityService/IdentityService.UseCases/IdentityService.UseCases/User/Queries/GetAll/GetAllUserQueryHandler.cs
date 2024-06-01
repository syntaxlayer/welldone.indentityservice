using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatorRInteraces;
using IdentityService.Entities;

namespace IdentityService.UseCases.UserQueries.GetAll;

public class GetAllUserQueryHandler(IRepositoryBase<User, Guid> repository) : IRequestHandler<GetAllUsersQuery, ICollection<User>>
{
    public async Task<ICollection<User>> Handle(GetAllUsersQuery request)
    {
        var result = await repository.Get(new UserQuery() { Filter = _ => true, Limit = 1000 });
        return result;
    }
}