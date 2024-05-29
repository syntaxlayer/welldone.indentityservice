using IdentityService.Entities;
using IdentityService.Interfaces.MediatorRInteraces;
using IdentityService.Web.DtoModels;

namespace IdentityService.UseCases.UserCommands.CreateUser;

public class CreateUserCommand() : IRequest<User>
{
    public required SignUpUserDto User { get; set; }
}