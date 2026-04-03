using AutoMapper;
using LocalGov.Contracts.DTOs;
using LocalGov.Entities.Models;
using LocalGov.Repository.Contracts;
using LocalGov.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service
{
    public class CompanyService : ICompanyService
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CompanyService(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync(bool trackChanges)
        {
            var companies = await _repository.Company.GetAllCompaniesAsync(trackChanges);
            return _mapper.Map<IEnumerable<CompanyDto>>(companies);

        }

        public async Task<CompanyDto> GetCompanyAsync(Guid companyId, bool trackChanges)
        {
            var company = await _repository.Company.GetCompanyAsync(companyId, trackChanges);
            if(company is null)
            {
                throw new KeyNotFoundException($"Company with id {companyId} was not found");
            }

            return _mapper.Map<CompanyDto>(company);
        }

        public async Task<CompanyDto> CreateCompanyAsync(CompanyForCreationDto companyDto)
        {
            var company = _mapper.Map<Company>(companyDto);
            _repository.Company.CreateCompany(company);
            await _repository.SaveAsync();
            return _mapper.Map<CompanyDto>(company);
        }

        public async Task UpdateCompanyAsync(Guid companyId, CompanyForUpdateDto companyDto, bool trackChanges)
        {
            var company = await _repository.Company.GetCompanyAsync(companyId, trackChanges);
            if (company is null)
            {
                throw new KeyNotFoundException($"Company with id {companyId} was not found.");
            }
            _mapper.Map(companyDto, company);
            await _repository.SaveAsync();
        }

        public async Task DeleteCompanyAsync(Guid companyId, bool trackChanges)
        {
            await _repository.Company.DeleteCompanyDirectAsync(companyId);
        }

        //public async Task DeleteCompanyAsync(Guid companyId, bool trackChanges)
        //{
        //    var company = await _repository.Company.GetCompanyAsync(companyId, trackChanges);
        //    if(company is null)
        //    {
        //        throw new KeyNotFoundException($"Company with id{companyId} was not found");
        //    }
        //    _repository.Company.DeleteCompany(company);
        //    await _repository.SaveAsync();

        //}


    }
}
