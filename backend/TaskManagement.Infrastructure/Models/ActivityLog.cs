using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Models
{
    public partial class ActivityLog
    {
        public int Id { get; set; }

        public string EntityType { get; set; } = null!;

        public int EntityId { get; set; }

        public string Action { get; set; } = null!;

        public int? UserId { get; set; }

        public string? Changes { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual User? User { get; set; }
    }
}
