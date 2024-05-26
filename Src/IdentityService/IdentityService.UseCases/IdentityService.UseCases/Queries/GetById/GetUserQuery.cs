using IdentityService.Entities.Entites;
using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.Queries.GetById;

public class GetUserQuery(Guid userId) : IRequest<User>
{
    public required Guid UserId { get; set; } = userId;
}