using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.Security.GenerateHash;

public class GenerateHashCommand() : IRequest<string>
{
    public required string Password { get; set; }
    public required string Salt { get; set; }
}

