using System.Threading.Tasks;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces
{
    public interface IActivityLogService
    {
        System.Threading.Tasks.Task LogAsync(string entityType, int entityId, string action, int? userId, string changes);
    }
}
