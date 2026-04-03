using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LocalGov.Entities.Models
{
    public class Company
    {
        [Column("CompanyId")]
        public Guid Id {  get; set; }

        [Column("Name")]
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Owner { get; set; }= string.Empty;

        [Required]
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; }

        //Navigation
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
