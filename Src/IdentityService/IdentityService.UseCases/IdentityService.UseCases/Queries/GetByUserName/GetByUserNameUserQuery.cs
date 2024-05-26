using IdentityService.Entities.Entites;
using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.Queries.GetByUserName;

public class GetByUserNameUserQuery(string userName) : IRequest<User>
{
    public required string UserName { get; set; } = userName;
}