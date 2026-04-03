using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Repository.Contracts
{
    public interface IRepositoryManager
    {
        ICompanyRepository Company { get; }
        IAuditRepository Audit { get; }

        Task SaveAsync();
    }
}
