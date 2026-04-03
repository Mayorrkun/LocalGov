using LocalGov.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service.Contracts
{
    public interface ICompanyService
    {
        Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync(bool trackChanges);
        Task<CompanyDto> GetCompanyAsync(Guid companyId, bool trackChanges);
        Task<CompanyDto> CreateCompanyAsync(CompanyForCreationDto company);
        Task UpdateCompanyAsync(Guid companyId, CompanyForUpdateDto company, bool trackChanges);
        Task DeleteCompanyAsync(Guid companyId, bool trackChanges);
    }
}
