using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.Security;

public class GetHashCommand() : IRequest<(string, string)>
{
    public required string Password { get; set; }
}

