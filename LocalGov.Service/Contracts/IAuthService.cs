using LocalGov.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service.Contracts
{
    public interface IAuthService
    {
        Task<bool> ValidateUserAsync(UserForLoginDto loginDto);
        Task<TokenDto> CreateTokenAsync(bool populateExpiry);
        Task<TokenDto> RefreshTokenAsync(RefreshTokenDto tokenDto);
    }
}
