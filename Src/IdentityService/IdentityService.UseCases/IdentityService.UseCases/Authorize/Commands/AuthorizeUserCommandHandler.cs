using AutoMapper;
using IdentityService.Entities;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatorRInteraces;
using IdentityService.UseCases.Security;
using IdentityService.UseCases.UserCommands.CreateUser;
using IdentityService.UseCases.UserQueries.GetByUserName;
using IdentityService.Web.DtoModels;

namespace IdentityService.UseCases.Authorize.Commands;

public class AuthorizeUserCommandHandler(IRepositoryBase<User, Guid> repository, IMapper mapper, IMediator mediator) : IRequestHandler<AuthorizeUserCommand, JwtTokenDto?>
{
    public async Task<JwtTokenDto?> Handle(AuthorizeUserCommand request)
    {
        var user = await mediator.Send(new GetByUserNameUserQuery() { UserName = request.User.UserName });
        if (user is null)
            return null;
        (string Salt, string Hash) passwordHash = await mediator.Send(new GetHashCommand(){Password = request.User.Password });
        if (passwordHash.Hash != user.PasswordHash)
            return null;

        return new JwtTokenDto
        {
            UserName = user.UserName,
            Email = user.Email,
            Id = user.Id,
            Role = user.Role,
        };
    }

}