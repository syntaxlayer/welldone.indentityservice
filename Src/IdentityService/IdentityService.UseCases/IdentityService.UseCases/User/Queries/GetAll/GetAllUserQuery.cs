using IdentityService.Interfaces.MediatorRInteraces;
using IdentityService.Entities;

namespace IdentityService.UseCases.UserQueries.GetAll;

public class GetAllUserQuery() : IRequest<ICollection<User>>
{
}