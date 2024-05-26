using IdentityService.Entities.Entites;
using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.Queries;

public class GetUserQuery(Guid userId) : IRequest<User>
{
    public Guid UserId = userId;
}