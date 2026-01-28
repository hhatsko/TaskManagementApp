namespace TaskManagement.API.GraphQL
{
    public class CustomErrorFilter : IErrorFilter
    {
        public IError OnError(IError error)
        {
            // Map UnauthorizedAccessException to user-friendly GraphQL error
            if (error.Exception is UnauthorizedAccessException unauthorized)
            {
                var message = string.IsNullOrWhiteSpace(unauthorized.Message)
                    ? "You are not authorized to perform this action."
                    : unauthorized.Message;
                return error.WithMessage(message);
            }
            // Map InvalidOperationException to its message (for business logic errors)
            if (error.Exception is InvalidOperationException invalidOp)
            {
                var message = string.IsNullOrWhiteSpace(invalidOp.Message)
                    ? "An operation error occurred."
                    : invalidOp.Message;
                return error.WithMessage(message);
            }
            // Map InvalidTaskStatusTransitionException to its message
            if (error.Exception?.GetType().Name == "InvalidTaskStatusTransitionException")
            {
                var message = string.IsNullOrWhiteSpace(error.Exception.Message)
                    ? "Invalid task status transition."
                    : error.Exception.Message;
                return error.WithMessage(message);
            }
            // Optionally, map other exceptions here
            return error;
        }
    }
}
