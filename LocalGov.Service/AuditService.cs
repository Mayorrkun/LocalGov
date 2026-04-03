using AutoMapper;
using LocalGov.Contracts.DTOs;
using LocalGov.Entities.Models;
using LocalGov.Repository;
using LocalGov.Repository.Contracts;
using LocalGov.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalGov.Service
{
    public class AuditService : IAuditService
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public AuditService(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AuditDto>>GetAllAuditLogsAsync(bool trackChanges)
        {
            var logs = await _repository.Audit.GetAllAuditLogsAsync(trackChanges);
            return _mapper.Map<IEnumerable<AuditDto>>(logs);
        }

        public async Task LogAsync(string actorName, string action, string description)
        {
            var audit = new Audit
            {
                ActorName = actorName,
                Action = action,
                Description = description,
                Timestamp = DateTime.UtcNow
            };

            _repository.Audit.CreateAuditLog(audit);
            await _repository.SaveAsync();
        }
    }
}
