using LocalGov.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service.Contracts
{
    public interface IAuditService
    {
        Task<IEnumerable<AuditDto>> GetAllAuditLogsAsync(bool trackChanges);
        Task LogAsync(string actorName, string action, string description);
    }
}
