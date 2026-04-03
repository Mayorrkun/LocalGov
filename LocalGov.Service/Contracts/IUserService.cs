using LocalGov.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service.Contracts
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto> GetUserAsync(string userId);
        Task<UserDto> CreateUserAsync(UserForRegistrationDto user);
        Task UpdateUserAsync(string userId, UserForUpdateDto user);
        Task DeleteUserAsync(string userId);
    }
}
