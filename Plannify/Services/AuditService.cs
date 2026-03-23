using Plannify.Models;
using Plannify.Services.Interfaces;

namespace Plannify.Services
{
    public class AuditService : IAuditService
    {
        public Task<List<AuditLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            throw new NotImplementedException();
        }

        public Task<List<AuditLog>> GetLogsForEntityAsync(string entityType, Guid entityId, int limit = 50)
        {
            throw new NotImplementedException();
        }

        public Task<List<AuditLog>> GetLogsForUserAsync(string performedBy, int limit = 100)
        {
            throw new NotImplementedException();
        }

        public Task LogAsync(string actionType, string entityType, Guid entityId, string performedBy, string? details = null, bool isSuccess = true, string? errorMessage = null)
        {
            throw new NotImplementedException();
        }
    }
}
