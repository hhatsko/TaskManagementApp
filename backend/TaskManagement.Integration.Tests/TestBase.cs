using Microsoft.Extensions.DependencyInjection;
using TaskManagementClientNS;

namespace TaskManagement.Integration.Tests
{
    public class TestBase : IDisposable
    {
        // Helper to create an HttpClient with the auth token
        protected HttpClient CreateAuthHttpClient(string token)
        {
            var handler = new AuthHeaderHandler(token)
            {
                InnerHandler = Factory.Server.CreateHandler(),
            };
            return new HttpClient(handler)
            {
                BaseAddress = new Uri(Factory.Server.BaseAddress, "/graphql"),
            };
        }

        protected CustomWebApplicationFactory Factory { get; }
        protected ITaskManagementClient Client { get; }
        private static readonly Dictionary<string, string> _tokenCache = new(); // Cache tokens to avoid duplicate registrations

        protected TestBase(CustomWebApplicationFactory factory)
        {
            Factory = factory;
            Factory.InitializeDatabase(); // Initialize database once
            // Get StrawberryShake client from DI
            Client = factory.Services.GetRequiredService<ITaskManagementClient>();
        }

        // Removed raw GraphQL execution helper

        /// <summary>
        /// Gets authentication token for a user (registers if needed, otherwise logs in) using StrawberryShake
        /// </summary>
        protected async Task<string> GetAuthTokenAsync(string email, string password)
        {
            // Check cache first
            if (_tokenCache.TryGetValue(email, out var cachedToken))
            {
                return cachedToken;
            }

            // Try register

            var registerResult = await Client.Register.ExecuteAsync(
                new RegisterInput
                {
                    Email = email,
                    Password = password,
                    FirstName = "Test",
                    LastName = "User",
                }
            );

            var regToken = registerResult.Data?.Register?.Token;
            if (!string.IsNullOrEmpty(regToken))
            {
                _tokenCache[email] = regToken;
                return regToken;
            }

            // If registration fails (user exists), try login
            var loginResult = await Client.Login.ExecuteAsync(
                new LoginInput { Email = email, Password = password }
            );

            var loginToken = loginResult.Data?.Login?.Token;
            if (!string.IsNullOrEmpty(loginToken))
            {
                _tokenCache[email] = loginToken;
                return loginToken;
            }

            throw new Exception(
                $"Failed to get auth token for {email}. Register errors: {string.Join(", ", registerResult.Errors.Select(e => e.Message))}; Login errors: {string.Join(", ", loginResult.Errors.Select(e => e.Message))}"
            );
        }

        /// <summary>
        /// Creates a project and returns its ID using StrawberryShake
        /// </summary>
        protected async Task<int> CreateProjectAsync(string name, string description, string token)
        {
            // Pass token using a custom handler for test flexibility
            var result = await Client
                .CreateProject.WithHttpClient(CreateAuthHttpClient(token))
                .ExecuteAsync(new CreateProjectInput { Name = name, Description = description });
            var id = result.Data?.CreateProject?.Id;
            if (id == null)
                throw new Exception(
                    $"Failed to create project. Errors: {string.Join(", ", result.Errors.Select(e => e.Message))}"
                );
            return id.Value;
        }

        /// <summary>
        /// Creates a task and returns its ID using StrawberryShake
        /// </summary>
        protected async Task<int> CreateTaskAsync(
            int projectId,
            string title,
            string description,
            string token
        )
        {
            // Pass token using a custom handler for test flexibility
            var result = await Client
                .CreateTask.WithHttpClient(CreateAuthHttpClient(token))
                .ExecuteAsync(
                    new CreateTaskInput
                    {
                        ProjectId = projectId,
                        Title = title,
                        Description = description,
                        Priority = "Medium",
                    }
                );
            var id = result.Data?.CreateTask?.Id;
            if (id == null)
                throw new Exception(
                    $"Failed to create task. Errors: {string.Join(", ", result.Errors.Select(e => e.Message))}"
                );
            return id.Value;
        }

        // Unique identifier helpers for test data isolation
        protected string UniqueEmail(string prefix = "test") =>
            $"{prefix}_{Guid.NewGuid():N}@test.com";

        protected string UniqueName(string prefix = "Test") => $"{prefix}_{Guid.NewGuid():N}";

        protected string UniqueDescription(string prefix = "Description") =>
            $"{prefix}_{Guid.NewGuid():N}";

        public void Dispose()
        {
            // No need to dispose StrawberryShake client
            GC.SuppressFinalize(this);
        }
    }
}
