using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LocalGov.Entities.Models
{
    public class Role : IdentityRole
    {

        [MaxLength(200,ErrorMessage ="Maximum Length of this field is 50 characters")]
        public String Description { get; set; } = string.Empty;

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; }

    }
}
