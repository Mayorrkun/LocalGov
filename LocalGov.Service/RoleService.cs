using AutoMapper;
using LocalGov.Contracts.DTOs;
using LocalGov.Entities.Models;
using LocalGov.Service.Contracts;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<Role> _roleManager;
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        public RoleService(RoleManager<Role> roleManager, UserManager<User> userManager, IMapper mapper)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
        {
            var roles = _roleManager.Roles.ToList();
            var rolesDto = new List<RoleDto>();

            foreach(var role in roles)
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
                var dto = _mapper.Map<RoleDto>(role);
                dto.AssignedUsers = usersInRole.Count;
                rolesDto.Add(dto);
            }

            return rolesDto;
        }

        public async Task<RoleDto> GetRoleAsync(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);

            if(role is null)
            {
                throw new KeyNotFoundException($"Role with Id {roleId} was not found");
            }

            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);

            var dto = _mapper.Map<RoleDto>(role);
            dto.AssignedUsers = usersInRole.Count;

            return dto;

        }

        public async Task<RoleDto> CreateRoleAsync(RoleForCreationDto roleDto)
        {
            var role = _mapper.Map<Role>(roleDto);
            var result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException(errors);
            }
            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
            var dto = _mapper.Map<RoleDto>(role);
            dto.AssignedUsers = usersInRole.Count;

            return dto;
        }

        public async Task UpdateRoleAsync(string roleId, RoleForUpdateDto roleDto) {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role is null)
            {
                throw new KeyNotFoundException($"Role with the Id {roleId} was not found");
            }

            _mapper.Map(roleDto, role);
            await _roleManager.UpdateAsync(role);
        }

        public async Task DeleteRoleAsync(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role is null)
            {
                throw new KeyNotFoundException($"Role with the Id {roleId} was not found");
            }
            await _roleManager.DeleteAsync(role);
        }
    }
}
