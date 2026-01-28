using System;
using System.Threading.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Infrastructure.Services
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly TaskManagementDbContext _context;
        public ActivityLogService(TaskManagementDbContext context)
        {
            _context = context;
        }

        public async System.Threading.Tasks.Task LogAsync(string entityType, int entityId, string action, int? userId, string changes)
        {
            var log = new ActivityLog
            {
                EntityType = entityType,
                EntityId = entityId,
                Action = action,
                UserId = userId,
                Changes = changes,
                CreatedAt = DateTime.UtcNow,
            };
            _context.ActivityLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
