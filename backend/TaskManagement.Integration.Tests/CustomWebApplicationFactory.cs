using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Infrastructure.Models;

namespace TaskManagement.Integration.Tests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IDisposable
    {
        private static readonly string _dbName = $"TaskManagementTest_{Guid.NewGuid()}";
        private static bool _dbInitialized;
        private static readonly object _dbLock = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                // Register the factory itself so it can be resolved for HttpClient handler
                services.AddSingleton<CustomWebApplicationFactory>(this);
                // Register TestServer in DI so StrawberryShake handler can resolve it
                services.AddSingleton<TestServer>(sp => this.Server);

                // Remove production DbContext
                var descriptor = services.SingleOrDefault(d =>
                    d.ServiceType == typeof(DbContextOptions<TaskManagementDbContext>)
                );
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add test DbContext with SQL Server LocalDB (SAME provider, different database)
                services.AddDbContext<TaskManagementDbContext>(options =>
                {
                    options.UseSqlServer(
                        $"Server=(localdb)\\mssqllocaldb;Database={_dbName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
                    );
                });

                // Register a named HttpClient for StrawberryShake that uses the test server's handler and base address
                services
                    .AddHttpClient(
                        "TaskManagementClient",
                        (sp, client) =>
                        {
                            var testServer = sp.GetRequiredService<TestServer>();
                            // Ensure /graphql is appended to the BaseAddress
                            var baseUri = new Uri(testServer.BaseAddress, "/graphql");
                            client.BaseAddress = baseUri;
                            client.DefaultRequestHeaders.Clear();
                        }
                    )
                    .ConfigurePrimaryHttpMessageHandler(sp =>
                        sp.GetRequiredService<TestServer>().CreateHandler()
                    );

                // Register StrawberryShake GraphQL client for integration tests using the named client
                services
                    .AddTaskManagementClient()
                    .ConfigureHttpClient(
                        (sp, client) =>
                        {
                            var testServer = sp.GetRequiredService<TestServer>();
                            // Ensure /graphql is appended to the BaseAddress
                            var baseUri = new Uri(testServer.BaseAddress, "/graphql");
                            client.BaseAddress = baseUri;
                            client.DefaultRequestHeaders.Clear();
                        }
                    );
            });

            base.ConfigureWebHost(builder);
        }

        public void InitializeDatabase()
        {
            if (_dbInitialized)
                return;

            lock (_dbLock)
            {
                if (_dbInitialized)
                    return;

                using var scope = Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
                context.Database.EnsureCreated();
                _dbInitialized = true;
            }
        }

        public new void Dispose()
        {
            try
            {
                using var scope = Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<TaskManagementDbContext>();
                context.Database.EnsureDeleted();
            }
            catch
            {
                // Ignore cleanup errors
            }

            base.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
