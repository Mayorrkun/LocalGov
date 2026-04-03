using LocalGov.Contracts.DTOs;
using LocalGov.Service.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalGov.API.Controllers
{

    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IServiceManager _service;

        public UsersController(IServiceManager service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _service.UserService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}", Name = "UserById")]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await _service.UserService.GetUserAsync(id);
            return Ok(user);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> CreateUser([FromBody] UserForRegistrationDto userDto)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            var user = await _service.UserService.CreateUserAsync(userDto);
            return CreatedAtRoute("UserById", new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> UpdateUser(string id, [FromBody] UserForUpdateDto userDto)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            await _service.UserService.UpdateUserAsync(id, userDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            await _service.UserService.DeleteUserAsync(id);
            return NoContent();
        }
    }
}
