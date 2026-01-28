using System.Diagnostics.CodeAnalysis;

namespace TaskManagement.API.GraphQL.Inputs
{
    /// <summary>
    /// Input type for creating a task
    /// </summary>
    [ExcludeFromCodeCoverage]
    public record CreateTaskInput(
        int ProjectId,
        string Title,
        string? Description,
        string Priority,
        DateTime? DueDate
    );
}
