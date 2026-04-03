using LocalGov.Service.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalGov.API.Controllers
{
    [ApiController]
    [Route("api/auditlogs")]
    [Authorize]
    public class AuditLogsController : ControllerBase
    {
        private readonly IServiceManager _service;

        public AuditLogsController(IServiceManager service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAuditLogs()
        {
            var logs = await _service.AuditService.GetAllAuditLogsAsync(trackChanges: false);
            return Ok(logs);
        }
    }
}
