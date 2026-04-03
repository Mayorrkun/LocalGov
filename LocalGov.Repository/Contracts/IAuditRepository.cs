using LocalGov.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Repository.Contracts
{
    public interface IAuditRepository
    {
        Task<IEnumerable<Audit>> GetAllAuditLogsAsync(bool trackChanges);
        Task<Audit?> GetAuditLogAsync(Guid auditId, bool trackChanges);

        void CreateAuditLog(Audit audit);
    }
}
