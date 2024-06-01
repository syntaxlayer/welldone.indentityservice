using AutoMapper;
using IdentityService.Interfaces.MediatorRInteraces;
using IdentityService.Models.DtoModels;
using IdentityService.UseCases.Identity.Commands.GetIdentity;
using IdentityService.UseCases.UserCommands.CreateUser;
using IdentityService.UseCases.UserCommands.DeleteUser;
using IdentityService.UseCases.UserQueries.GetAll;
using IdentityService.UseCases.UserQueries.GetById;
using IdentityService.Web.DtoModels;
using IdentityService.Web.Extensions;
using IdentityService.Web.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.Web.Controllers
{
    [ApiController]
    public class UserController(
        AuthOptions authOptions,
        IMapper mapper,
        IMediator mediator)
        : ControllerBase
    {

        [HttpGet("Users")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<UserDto>> GetAllUsers()
        {
            var user = await mediator.Send(new GetAllUsersQuery());
            if (user is null)
                return BadRequest("The user not found.");
            return Ok(mapper.Map<UserDto>(user));
        }

        [HttpGet("user/{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<UserDto>> GetUser([FromRoute] Guid id)
        {
            var user = await mediator.Send(new GetUserQuery(){UserId = id});
            if(user is null) 
                return BadRequest("The user not found.");
            return Ok(mapper.Map<UserDto>(user));
        }

        [HttpDelete("user/{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteUser([FromRoute] Guid id)
        {
            var user = await mediator.Send(new GetUserQuery(){UserId = id});
            if (user is null)
                return NotFound("The user not found.");
            if (!user.IsActive)
                return NotFound("The user has already been deleted.");
            var result = await mediator.Send(new DeleteUserByIdCommand() { Id = id });

            if (result)
                return StatusCode(500, "An error occurred while deleting the user.");
            else
                return Ok($"The user {user.UserName} has been deleted successfully.");
        }

        [HttpPost("CreateUser")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<UserDto>> CreateUser([FromBody] SignUpUserDto user)
        {
            var result = await mediator.Send(new CreateUserCommand() { User = user });

            if (result == null!)
                return Conflict("The user with this name already exists.");

            return Ok(mapper.Map<UserDto>(result));
        }

        [HttpPost("authorize")]
        [AllowAnonymous]
        public async Task<ActionResult<string>> GetToken([FromBody] LogInUserDto user)
        {
            var identity = await mediator.Send(new GetIdentityCommand() { User = user });
            if (identity == null!)
                return BadRequest(new { errorText = "Invalid username or password." });
            var encodedJwt = TokenProducer.GetJWTToken(identity.Claims, authOptions);
            var response = new
            {
                token = encodedJwt,
                username = identity.Name
            };
            return Ok(response);
        }

    }
}
