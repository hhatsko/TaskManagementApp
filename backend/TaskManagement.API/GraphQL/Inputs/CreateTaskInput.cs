namespace TaskManagement.API.GraphQL.Inputs;

/// <summary>
/// Input type for creating a task
/// </summary>
public record CreateTaskInput(
    int ProjectId,
    string Title,
    string? Description,
    string Priority,
    DateTime? DueDate
);
