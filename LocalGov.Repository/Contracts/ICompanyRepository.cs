using LocalGov.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Repository.Contracts
{
    public interface ICompanyRepository
    {
        Task<IEnumerable<Company>> GetAllCompaniesAsync(bool trackChanges);
        Task<Company?> GetCompanyAsync(Guid companyId, bool trackChanges);
        void CreateCompany(Company company);
        void DeleteCompany(Company company);

        Task DeleteCompanyDirectAsync(Guid companyId);
    }
}
