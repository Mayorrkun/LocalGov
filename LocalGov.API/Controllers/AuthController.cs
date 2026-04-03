using LocalGov.Contracts.DTOs;
using LocalGov.Service.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace LocalGov.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IServiceManager _service;

        public AuthController(IServiceManager service) => _service = service;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserForLoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            var isValid = await _service.AuthService.ValidateUserAsync(loginDto);

            if (!isValid)
                return Unauthorized("Invalid email, password or inactive account");

            var token = await _service.AuthService.CreateTokenAsync(populateExpiry: true);
            return Ok(token);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto tokenDto)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            var token = await _service.AuthService.RefreshTokenAsync(tokenDto);
            return Ok(token);
        }
    }
}
