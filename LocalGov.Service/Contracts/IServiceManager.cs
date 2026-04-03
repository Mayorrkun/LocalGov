using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service.Contracts
{
    public interface IServiceManager
    {
        ICompanyService CompanyService {  get; }
        IUserService UserService { get; }
        IRoleService RoleService { get; }
        IAuditService AuditService { get; }
        IAuthService AuthService { get; }
    }
}
