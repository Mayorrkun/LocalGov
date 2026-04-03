using LocalGov.Contracts.DTOs;
using LocalGov.Service.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalGov.API.Controllers
{
    [ApiController]
    [Route("api/roles")]
    [Authorize]
    public class RolesController : ControllerBase
    {
        private readonly IServiceManager _service;

        public RolesController(IServiceManager service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _service.RoleService.GetAllRolesAsync();
            return Ok(roles);
        }

        [HttpGet("{id}", Name = "RoleById")]
        public async Task<IActionResult> GetRole(string id)
        {
            var role = await _service.RoleService.GetRoleAsync(id);
            return Ok(role);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> CreateRole([FromBody] RoleForCreationDto roleDto)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            var role = await _service.RoleService.CreateRoleAsync(roleDto);
            return CreatedAtRoute("RoleById", new { id = role.Id }, role);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> UpdateRole(string id, [FromBody] RoleForUpdateDto roleDto)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            await _service.RoleService.UpdateRoleAsync(id, roleDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeleteRole(string id)
        {
            await _service.RoleService.DeleteRoleAsync(id);
            return NoContent();
        }
    }
}
