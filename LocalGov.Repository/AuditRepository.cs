using LocalGov.Entities.Models;
using LocalGov.Repository.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Repository
{
    public class AuditRepository : RepositoryBase<Audit>, IAuditRepository
    {
        public AuditRepository(RepositoryContext context) : base(context) { }

        public async Task<IEnumerable<Audit>> GetAllAuditLogsAsync(bool trackChanges) =>
            await FindAll(trackChanges)
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();

        public async Task<Audit?> GetAuditLogAsync(Guid auditId, bool trackChanges) =>
            await FindByCondition(a => a.Id == auditId, trackChanges)
            .SingleOrDefaultAsync();

        public void CreateAuditLog(Audit audit) => Create(audit);

    }
}
