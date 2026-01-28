using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Text.Json;
using TaskManagement.API;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Integration.Tests;

public class TestBase : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    protected WebApplicationFactory<Program> Factory { get; }
    protected HttpClient Client { get; }
    private static readonly string _dbName = $"TaskManagementTest_{Guid.NewGuid()}";
    private static bool _dbInitialized;
    private static readonly object _dbLock = new();
    private static readonly Dictionary<string, string> _tokenCache = new(); // Cache tokens to avoid duplicate registrations

    protected TestBase(WebApplicationFactory<Program> factory)
    {
        Factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                // Remove the existing DbContext
                var dbContextDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TaskManagementDbContext>));
                if (dbContextDescriptor != null)
                {
                    services.Remove(dbContextDescriptor);
                }

                // Add SQL Server LocalDB for testing - SHARED database per test class
                services.AddDbContext<TaskManagementDbContext>(options =>
                {
                    options.UseSqlServer(
                        $"Server=(localdb)\\mssqllocaldb;Database={_dbName};Trusted_Connection=True;TrustServerCertificate=True;",
                        sqlOptions => sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(2),
                            errorNumbersToAdd: null));
                });
                
                // Enable detailed GraphQL errors for testing
                services.AddGraphQLServer()
                    .ModifyRequestOptions(opt => opt.IncludeExceptionDetails = true);
            });
        });

        Client = Factory.CreateClient();
    }

    /// <summary>
    /// Ensures database is created - called automatically by helper methods
    /// </summary>
    private void EnsureDatabase()
    {
        if (_dbInitialized) return;
        
        lock (_dbLock)
        {
            if (_dbInitialized) return;
            
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
            context.Database.EnsureCreated();
            _dbInitialized = true;
        }
    }

    /// <summary>
    /// Executes a GraphQL query or mutation
    /// </summary>
    protected async Task<JsonElement> ExecuteGraphQLAsync(string query, string? token = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/graphql")
        {
            Content = JsonContent.Create(new { query })
        };

        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Add("Authorization", $"Bearer {token}");
        }

        var response = await Client.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();
        
        // Return parsed JSON
        return JsonDocument.Parse(content).RootElement;
    }

    /// <summary>
    /// Gets authentication token for a user (registers if needed, otherwise logs in)
    /// </summary>
    protected async Task<string> GetAuthTokenAsync(string email, string password)
    {
        EnsureDatabase(); // Ensure DB is created before any operations
        
        // Check cache first
        if (_tokenCache.TryGetValue(email, out var cachedToken))
        {
            return cachedToken;
        }
        
        // Try to register user first
        var registerMutation = $@"
            mutation {{
                register(input: {{
                    email: ""{email}""
                    password: ""{password}""
                    firstName: ""Test""
                    lastName: ""User""
                }}) {{
                    token
                    user {{
                        id
                        email
                    }}
                }}
            }}";

        var response = await ExecuteGraphQLAsync(registerMutation);

        // Check if registration succeeded (no errors and has data)
        if (!response.TryGetProperty("errors", out _) &&
            response.TryGetProperty("data", out var registerData) &&
            registerData.TryGetProperty("register", out var registerResult) &&
            registerResult.ValueKind != System.Text.Json.JsonValueKind.Null &&
            registerResult.TryGetProperty("token", out var registerToken))
        {
            var token = registerToken.GetString();
            if (!string.IsNullOrEmpty(token))
            {
                _tokenCache[email] = token;
                return token;
            }
        }

        // If registration fails (user exists), try login
        var loginMutation = $@"
            mutation {{
                login(input: {{
                    email: ""{email}""
                    password: ""{password}""
                }}) {{
                    token
                    user {{
                        id
                        email
                    }}
                }}
            }}";

        response = await ExecuteGraphQLAsync(loginMutation);
        
        if (!response.TryGetProperty("errors", out _) &&
            response.TryGetProperty("data", out var loginData) &&
            loginData.TryGetProperty("login", out var loginResult) &&
            loginResult.ValueKind != System.Text.Json.JsonValueKind.Null &&
            loginResult.TryGetProperty("token", out var loginToken))
        {
            var token = loginToken.GetString()!;
            _tokenCache[email] = token;
            return token;
        }

        throw new Exception($"Failed to get auth token for {email}. Response: {response}");
    }

    /// <summary>
    /// Creates a project and returns its ID
    /// </summary>
    protected async Task<int> CreateProjectAsync(string name, string description, string token)
    {
        var mutation = $@"
            mutation {{
                createProject(input: {{
                    name: ""{name}""
                    description: ""{description}""
                }}) {{
                    id
                }}
            }}";

        var response = await ExecuteGraphQLAsync(mutation, token);
        return int.Parse(response.GetProperty("data").GetProperty("createProject").GetProperty("id").ToString());
    }

    /// <summary>
    /// Creates a task and returns its ID
    /// </summary>
    protected async Task<int> CreateTaskAsync(int projectId, string title, string description, string token)
    {
        var mutation = $@"
            mutation {{
                createTask(input: {{
                    projectId: {projectId}
                    title: ""{title}""
                    description: ""{description}""
                    priority: MEDIUM
                }}) {{
                    id
                }}
            }}";

        var response = await ExecuteGraphQLAsync(mutation, token);
        return int.Parse(response.GetProperty("data").GetProperty("createTask").GetProperty("id").ToString());
    }

    public void Dispose()
    {
        // Clean up database after test
        try
        {
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
            context.Database.EnsureDeleted();
        }
        catch
        {
            // Ignore cleanup errors
        }
        
        Client?.Dispose();
        GC.SuppressFinalize(this);
    }
}
