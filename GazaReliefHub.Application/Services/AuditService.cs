using GazaReliefHub.Application.Interfaces;
using GazaReliefHub.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Text.Json;

namespace GazaReliefHub.Application.Services
{
    public class AuditService : IAuditService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogAsync(
            string action,
            string entityName,
            string? entityId = null,
            string? oldValues = null,
            string? newValues = null)
        {
            var context = _httpContextAccessor.HttpContext;

            var userId = context?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = context?.User.FindFirst(ClaimTypes.Name)?.Value ?? "النظام";
            var ipAddress = context?.Connection.RemoteIpAddress?.ToString();

            var log = new AuditLog
            {
                UserId = userId != null ? Guid.Parse(userId) : null,
                UserName = userName,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                OldValues = oldValues,
                NewValues = newValues,
                IpAddress = ipAddress
            };

            await _unitOfWork.AuditLogs.AddAsync(log);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}