using IdentityService.Entities;
using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.UserQueries.GetByUserName;

public class GetByUserNameUserQuery() : IRequest<User?>
{
    public required string UserName { get; set; }
}