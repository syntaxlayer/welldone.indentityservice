using AutoMapper;
using IdentityService.Entities;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatorRInteraces;
using IdentityService.UseCases;
using IdentityService.UseCases.UserQueries.GetById;
using IdentityService.UseCases.UserQueries.GetByUserName;
using IdentityService.Web.DtoModels;
using IdentityService.Web.Extensions;
using IdentityService.Web.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using IdentityService.UseCases.UserCommands.CreateUser;

namespace IdentityService.Web.Controllers
{
    [ApiController]
    public class UserController(
        IRepositoryBase<User, Guid> db,
        AuthOptions authOptions,
        IMapper mapper,
        IMediator mediator)
        : ControllerBase
    {
        private readonly IRepositoryBase<User, Guid> _db = db;
        private readonly AuthOptions _authOptions = authOptions;
        private readonly IMapper _mapper = mapper;
        private readonly PasswordSecurityHandler _psm = new();
        private readonly IMediator _mediator = mediator;

        [HttpGet("user/{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<UserDto>> GetUser([FromRoute] Guid id)
        {
            var user = await _mediator.Send(new GetUserQuery(){UserId = id});
            if(user is null) 
                return BadRequest("Пользователь не найден");
            return Ok(_mapper.Map<UserDto>(user));
        }

        public async Task<IActionResult> DeleteUser([FromRoute] Guid id)
        {
            var user = await _mediator.Send(new GetUserQuery(){UserId = id});
            if (user is null)
                return BadRequest("Пользователь не найден");
            if (!user.IsActive)
                return BadRequest("Пользователен уже удалён");
            await _db.Delete(user);
            return Ok($"Пользователь {user.UserName} успешно удалён");
        }

        [HttpPost("authorize")]
        [AllowAnonymous]
        public async Task<ActionResult<string>> GetToken([FromBody] LogInUserDto user)
        {
            var identity = await GetIdentity(user);
            if (identity == null)
                return BadRequest(new { errorText = "Invalid username or password." });
            var encodedJwt = TokenProducer.GetJWTToken(identity.Claims, _authOptions);
            var response = new
            {
                token = encodedJwt,
                username = identity.Name
            };
            return Ok(response);
        }

        [HttpPost("CreateUser")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<UserDto>> CreateUser([FromBody] SignUpUserDto user)
        {
            var result = await mediator.Send(new CreateUserCommand(){User = user});

            if (result == null!)
                return BadRequest("Пользователь с таким именем уже существует");

            return Ok(mapper.Map<UserDto>(result));
        }

        private async Task<ClaimsIdentity> GetIdentity(LogInUserDto user)
        {
            //TODO Добавить кеширование и проверки
            var person = await AuthorizeUser(user);

            if (person is null) return null!;

            var claims = new List<Claim>
                {
                    new Claim(ClaimsIdentity.DefaultNameClaimType, person.UserName),
                    new Claim(ClaimsIdentity.DefaultRoleClaimType, person.Role),
                    new Claim("ID", person.Id.ToString()),
                    new Claim("EMail",person.Email)
                };
            ClaimsIdentity claimsIdentity =
            new ClaimsIdentity(claims, "Token", ClaimsIdentity.DefaultNameClaimType,
                ClaimsIdentity.DefaultRoleClaimType);
            return claimsIdentity;
        }

        private async Task<JwtTokenDto?> AuthorizeUser(LogInUserDto user)
        {
            var entity = await _db.Get(new UserQuery { Filter = u => u.UserName == user.UserName });
            var x = entity.FirstOrDefault();
            var passwordHash = _psm.GetPasswordHash(user.Password, x.Salt);
            if (x == null! || passwordHash  != x.PasswordHash)
                return null;

            return new JwtTokenDto
            {
                UserName = x.UserName,
                Email = x.Email,
                Id = x.Id,
                Role = x.Role,
            };
        }
    }
}
