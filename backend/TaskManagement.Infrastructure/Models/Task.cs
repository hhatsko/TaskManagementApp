using System;
using System.Collections.Generic;

namespace TaskManagement.Infrastructure.Models;

public partial class Task
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int ProjectId { get; set; }

    public string Status { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public int? AssignedToId { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? AssignedTo { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Project Project { get; set; } = null!;
}
