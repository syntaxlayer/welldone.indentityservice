using System.Linq.Expressions;
using IdentityService.Entities.Entites;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.Queries.GetAll;

public class GetAllUserQueryHandler(IRepositoryBase<User, Guid> repository) : IRequestHandler<GetAllUserQuery, User>
{
    public async Task<User> Handle(GetAllUserQuery request)
    {
        var x = await repository.Get(new UserQuery(){Filter = _ => true, Limit = 1000});
        return x.FirstOrDefault();
    }
}