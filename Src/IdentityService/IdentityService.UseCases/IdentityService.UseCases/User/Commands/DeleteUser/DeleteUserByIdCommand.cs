using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.UserCommands.DeleteUser;

public class DeleteUserByIdCommand() : IRequest<bool>
{
    public required Guid Id { get; set; }
}