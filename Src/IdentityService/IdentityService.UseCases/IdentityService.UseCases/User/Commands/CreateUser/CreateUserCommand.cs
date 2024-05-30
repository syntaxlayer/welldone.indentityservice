using IdentityService.Entities;
using IdentityService.Interfaces.MediatorRInteraces;
using IdentityService.Models.DtoModels;
using IdentityService.Web.DtoModels;

namespace IdentityService.UseCases.UserCommands.CreateUser;

public class CreateUserCommand() : IRequest<UserDto>
{
    public required SignUpUserDto User { get; set; }
}