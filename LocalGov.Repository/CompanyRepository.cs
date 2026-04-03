using LocalGov.Entities.Models;
using LocalGov.Repository.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Repository
{
    public class CompanyRepository : RepositoryBase<Company>,ICompanyRepository
    {
        public CompanyRepository(RepositoryContext context) : base(context) { }

        public async Task<IEnumerable<Company>> GetAllCompaniesAsync(bool trackChanges) =>
             await FindAll(trackChanges)
                .Include(c => c.Users)
                .OrderBy(c => c.Name)
                .ToListAsync();
        public async Task<Company?> GetCompanyAsync(Guid companyId, bool trackChanges) =>
            await FindByCondition(c => c.Id == companyId, trackChanges)
            .SingleOrDefaultAsync();

        public void CreateCompany(Company company) => Create(company);
        public void DeleteCompany(Company company) => Delete(company);

        public async Task DeleteCompanyDirectAsync(Guid companyId)
        {
            await RepositoryContext.Companies
                .Where(c => c.Id == companyId)
                .ExecuteDeleteAsync();
        }

    }
}
