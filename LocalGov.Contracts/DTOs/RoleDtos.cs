using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LocalGov.Contracts.DTOs
{
    public class RoleDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int AssignedUsers { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public record RoleForCreationDto(
        [Required][MaxLength] string Name,
        [MaxLength(200)] string Description);

    public record RoleForUpdateDto(
        [Required][MaxLength] string Name,
        [MaxLength(200)] string Description);
    
}
