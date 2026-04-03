using LocalGov.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service.Contracts
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAllRolesAsync();
        Task<RoleDto> GetRoleAsync(string roleId);
        Task<RoleDto> CreateRoleAsync(RoleForCreationDto role);
        Task UpdateRoleAsync(string roleId, RoleForUpdateDto role);
        Task DeleteRoleAsync(string roleId);
    }
}
