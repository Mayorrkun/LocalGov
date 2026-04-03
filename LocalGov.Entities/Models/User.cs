using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LocalGov.Entities.Models
{
    public class User : IdentityUser
    {
        [Required]
        [MaxLength(100, ErrorMessage = "Maximum Length for this field is 100 characters")]
        [MinLength(5, ErrorMessage = "Minimum Length for this field is 5 characters")]
        public string? FirstName {  get; set; }

        [Required]
        [MaxLength (100,ErrorMessage ="Maximum Length for this field is 100 characters")]
        [MinLength (5, ErrorMessage ="Minimum Length for this field is 5 characters")]
        public string? LastName { get; set; }

        public bool IsActive {  get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime ? LastLoginAt { get; set; }


        //Null for SuperAdmin
        [Column("CompanyId")]
        public Guid? CompanyId { get; set; }
        
        [ForeignKey(nameof(CompanyId))]
        public Company? Company {  get; set; }

        //RefreshToken I guess ?
        public string ? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }

    }
}
