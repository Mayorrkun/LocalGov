using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Contracts.DTOs
{
    public class AuditDto
    {
        public Guid Id { get; set; }
        public string ActorName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

}
