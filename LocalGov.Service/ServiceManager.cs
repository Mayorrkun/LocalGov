using AutoMapper;
using LocalGov.Entities.Models;
using LocalGov.Repository.Contracts;
using LocalGov.Service.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<ICompanyService> _companyService;
        private readonly Lazy<IUserService> _userService;
        private readonly Lazy<IRoleService> _roleService;
        private readonly Lazy<IAuditService> _auditService;
        private readonly Lazy<IAuthService> _authService;

        public ServiceManager(
            IRepositoryManager repository, 
            IMapper mapper, 
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            IConfiguration configuration)
        {
            _companyService = new Lazy<ICompanyService>(() => new CompanyService(repository, mapper));
            _userService = new Lazy<IUserService>(() => new UserService(userManager, mapper));
            _roleService = new Lazy<IRoleService>(() => new RoleService(roleManager, userManager, mapper));
            _auditService = new Lazy<IAuditService>(() => new AuditService(repository, mapper));
            _authService = new Lazy<IAuthService>(() => new AuthService(userManager, configuration));
        }

        public ICompanyService CompanyService => _companyService.Value;
        public IUserService UserService => _userService.Value;
        public IRoleService RoleService => _roleService.Value;
        public IAuditService AuditService => _auditService.Value;
        public IAuthService AuthService => _authService.Value;

    }
}
