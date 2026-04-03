using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LocalGov.Contracts.DTOs
{
    public class CompanyDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int NumberOfUsers    { get; set; }
        public DateTime CreatedAt { get; set; }
        }

    public record CompanyForCreationDto(
        [Required][MaxLength(200)] string Name,
        [Required][MaxLength(100)] string Owner);

    public record CompanyForUpdateDto(
        [Required][MaxLength(200)] string Name,
        [Required][MaxLength(100)] string Owner,
        bool IsActive);
}
