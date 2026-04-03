using AutoMapper;
using LocalGov.Contracts.DTOs;
using LocalGov.Entities.Models;
using LocalGov.Repository.Contracts;
using LocalGov.Service.Contracts;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;

       public UserService(UserManager<User> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = _userManager.Users.ToList();
            var usersDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var dto = _mapper.Map<UserDto>(user) with
                {
                    Role = roles.FirstOrDefault()
                };
                usersDtos.Add(dto);
            }

            return usersDtos;
        }

        public async Task<UserDto> GetUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                throw new KeyNotFoundException($"The user with id {userId} was not found");
            }
            var roles = await _userManager.GetRolesAsync(user);
            return _mapper.Map<UserDto>(user) with { Role = roles.FirstOrDefault() };
        }

        public async Task<UserDto> CreateUserAsync(UserForRegistrationDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            user.UserName = userDto.Email;

            var result = await _userManager.CreateAsync(user, userDto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException(errors);
            }
            await _userManager.AddToRoleAsync(user, userDto.Role);
           
            return _mapper.Map<UserDto>(user) with { Role = userDto.Role };
        }

        public async Task UpdateUserAsync(string userId, UserForUpdateDto userDto)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                throw new KeyNotFoundException($"user with the id {userId} was not found");
            }

            _mapper.Map(userDto, user);

            //update role

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, userDto.Role);

            await _userManager.UpdateAsync(user);
        }

        public async Task DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if(user is null)
            {
                throw new KeyNotFoundException($"user with id {userId} was not found");
            }

            await _userManager.DeleteAsync(user);
        }

    }
}
