using IdentityService.Entities.Entites;
using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.Queries.GetByUserName;

public class GetByUserNameUserQuery(string userName) : IRequest<User>
{
    public readonly string UserName = userName;
}