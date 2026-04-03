using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LocalGov.Entities.Models
{
    public class Audit
    {
        public Guid Id { get; set; }

        [Column("ActorName")]
        [Required]
        [MaxLength(100, ErrorMessage ="Maximum length for this field is 100 characters")]
        public string ActorName {  get; set; } = string.Empty;

        [Column("Action")]
        [Required]
        [MaxLength(100, ErrorMessage = "Maximum length for this field is 100 characters")]
        public string Action { get; set; } = string.Empty;
        
        [Column("Description")]
        [MaxLength(500, ErrorMessage = "Maximum length for this field is 500 characters")]
        public string Description { get; set; } = string.Empty;

        [Column("TimeStamp")]
        public DateTime Timestamp { get; set; }


    }
}
