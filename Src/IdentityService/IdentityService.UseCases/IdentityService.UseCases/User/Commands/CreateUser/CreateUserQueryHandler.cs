using AutoMapper;
using IdentityService.Entities;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatorRInteraces;

namespace IdentityService.UseCases.UserCommands.CreateUser;

public class CreateUserCommandHandler(IRepositoryBase<User, Guid> repository, IMapper mapper) : IRequestHandler<CreateUserCommand, User>
{
    private readonly PasswordSecurityHandler _psm = new();
    public async Task<User> Handle(CreateUserCommand request)
    {
        var users = await repository.Get(new UserQuery() { Filter = _ => true, Limit = 1000 });
        var user = users.FirstOrDefault(u => u.UserName == request.User.UserName);
        if (user is not null)
            return null!;
        var newUser = mapper.Map<User>(request.User);
        newUser.Salt = _psm.GetSalt();
        newUser.PasswordHash = _psm.GetPasswordHash(newUser.Salt, request.User.Password);
        newUser.IsActive = true;
        return newUser;
    }
}