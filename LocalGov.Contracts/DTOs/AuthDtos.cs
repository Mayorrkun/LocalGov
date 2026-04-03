using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LocalGov.Contracts.DTOs
{
    public record UserForLoginDto(
        [Required][EmailAddress] string Email,
        [Required] string Password);

    public class TokenDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }

    public record RefreshTokenDto(
        [Required] string AccessToken,
        [Required] string RefreshToken);
}
