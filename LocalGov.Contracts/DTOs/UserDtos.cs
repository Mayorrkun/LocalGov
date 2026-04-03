using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LocalGov.Contracts.DTOs
{
    public record UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string? Role { get; set; }
        public Guid? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }
    };

    public record UserForRegistrationDto(
        [Required][MaxLength(50)] string FirstName,
        [Required][MaxLength(50)] string LastName,
        [Required][EmailAddress] string Email,
        [Required][MinLength(8)] string Password,
        [Required] string Role,
        Guid? CompanyId);

    public record UserForUpdateDto(
        [Required][MaxLength(50)] string FirstName,
        [Required][MaxLength(50)] string LastName,
        [Required] string Role,
        Guid? CompanyId,
        bool IsActive);
}
