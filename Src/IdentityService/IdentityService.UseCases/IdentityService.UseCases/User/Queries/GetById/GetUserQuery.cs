using IdentityService.Entities;
using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.UserQueries.GetById;

public class GetUserQuery() : IRequest<User?>
{
    public required Guid UserId { get; set; }
}