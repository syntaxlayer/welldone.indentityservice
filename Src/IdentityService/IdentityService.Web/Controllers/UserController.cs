using AutoMapper;
using IdentityService.Entities.Entites;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatRInterfaces;
using IdentityService.UseCases;
using IdentityService.UseCases.Mediator;
using IdentityService.Web.DtoModels;
using IdentityService.Web.Extensions;
using IdentityService.Web.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IdentityService.Web.Controllers
{
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IRepositoryBase<User, Guid> _db;
        private readonly AuthOptions _authOptions;
        private readonly IMapper _mapper;
        private readonly PasswordSecurityHandler _psm;
        private readonly IMediator _mediator;

        public UserController(IRepositoryBase<User, Guid> db, AuthOptions authOptions, IMapper mapper, IMediator mediator)
        {
            _db = db;
            _authOptions = authOptions;
            _mapper = mapper;
            _psm = new PasswordSecurityHandler();
            _mediator = mediator;
        }

        [HttpGet("user/{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<UserDto>> GetUser([FromRoute] Guid id)
        {
            var user = await _mediator.Send(new GetUserQuery(id));
            if(user is null) 
                return BadRequest("Пользователь не найден");
            return Ok(_mapper.Map<UserDto>(user));
        }

        public async Task<IActionResult> DeleteUser([FromRoute] Guid id)
        {
            var user = await _db.GetById(id);
            if(user is null)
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
            var result = await _db.Get(new UserQuery { Filter = u => u.UserName == user.UserName });

            if (result != null)
                return BadRequest("Пользователь с таким именем уже существует");

            var newUser = _mapper.Map<User>(user);
            newUser.Salt = _psm.GetSalt();
            newUser.PasswordHash = _psm.GetPasswordHash(newUser.Salt, user.Password);
            newUser.IsActive = true;

            //TODO BadRequest vs Exception
            try
            {
                var UserId = await _db.Create(newUser);
                var newUserDto = _mapper.Map<UserDto>(newUser);
                return Ok(newUserDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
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
                    new Claim("Role", person.Role),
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
            var passwordHash = _psm.GetPasswordHash(user.Password, entity.Salt);
            if (entity == null || passwordHash  != entity.PasswordHash)
                return null;

            return new JwtTokenDto
            {
                UserName = entity.UserName,
                Email = entity.Email,
                Id = entity.Id,
                Role = entity.Role,
            };
        }
    }
}
