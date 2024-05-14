using IdentityService.DataAccess.Postgress.Repository;
using IdentityService.Entities.Entites;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Web.DtoModels;
using IdentityService.Web.Extensions;
using IdentityService.Web.Options;
using Microsoft.AspNetCore.Authentication.OAuth;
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
        public UserController(IRepositoryBase<User, Guid> db, AuthOptions authOptions)
        {
            _db = db;
            _authOptions = authOptions;
        }

        [HttpGet("user/{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<UserDto?> GetUser([FromRoute] Guid id)
        {
            var user = await _db.GetById(id);
            return new UserDto
            {
                UserName = user.UserName,
                Password = user.Password,
                Role = user.Role,
                Email = user.Email,
            };
        }

        [HttpPost("authorize")]
        public async Task<ActionResult<string>> Token([FromBody] LogInUserDto user)
        {
            var identity = await GetIdentity(user);
            if (identity == null)
            {
                return BadRequest(new { errorText = "Invalid username or password." });
            }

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
            var result =await _db.Get(new UserQuery { Filter = u => u.UserName == user.UserName });
            if(result != null) 
                return BadRequest("Пользователь с таким именем уже существует");

            //TODO Добавить валидацию данных
            User newUser = new User
            {
                UserName = user.UserName,
                Password = user.Password,
                Email = user.Email,
                Role = "User",
            };
            
            try
            {
                //TODO нейминг, добвавить async
                var UserId = await _db.Create(newUser);

                UserDto newUserDto = new UserDto
                {
                    Id = UserId,
                    UserName = user.UserName,
                    Password = user.Password,
                    Email = user.Email,
                    Role = "User",
                };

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
            var person = await _db.AuthorizeUser(user);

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
    }
}
