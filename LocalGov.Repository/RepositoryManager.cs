using LocalGov.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Repository
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly RepositoryContext _context;
        private ICompanyRepository? _company;
        private IAuditRepository? _audit;

        public RepositoryManager(RepositoryContext context) => _context = context;

        public ICompanyRepository Company =>
            _company ??= new CompanyRepository(_context);

        public IAuditRepository Audit =>
            _audit ??= new AuditRepository(_context);

        public async Task SaveAsync() => await _context.SaveChangesAsync();
    }
}
