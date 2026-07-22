using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SP2026.Infrastructure;
using System.Linq;
using Xunit;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Moq;
using Respawn;
using System.Data.Common;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace SP2026.IntegrationTests;
    public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
    private DbConnection _dbConnection = null!;
    private Respawner _respawner = null!;

    public string ConnectionString { get; set; } = "Server=(localdb)\\MSSQLLocalDB;Database=SP2026_Test;Trusted_Connection=True;TrustServerCertificate=True";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<MyDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<MyDbContext>(options =>
            {
                options.UseSqlServer(ConnectionString);
            });
            var mockEvaluator = new Mock<IPolicyEvaluator>();

            var ticket = new AuthenticationTicket(
                new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, "RequireAdminRole")], "Test")),
                "TestScheme");

            mockEvaluator.Setup(x => x.AuthenticateAsync(It.IsAny<AuthorizationPolicy>(), It.IsAny<HttpContext>()))
                .ReturnsAsync(AuthenticateResult.Success(ticket));
            mockEvaluator.Setup(x => x.AuthorizeAsync(It.IsAny<AuthorizationPolicy>(), It.IsAny<AuthenticateResult>(), It.IsAny<HttpContext>(), It.IsAny<object>()))
                .ReturnsAsync(PolicyAuthorizationResult.Success());

            services.AddSingleton(mockEvaluator.Object);
        });
    }


    public async Task InitializeAsync()
    {
        _dbConnection = new SqlConnection(ConnectionString);
        await _dbConnection.OpenAsync();

        _respawner = await Respawner.CreateAsync(_dbConnection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            SchemasToInclude = ["dbo"]
        });
    }

    public async Task ResetDatabaseAsync()
    {
        await _respawner.ResetAsync(_dbConnection);
    }

    public new async Task DisposeAsync()
    {
        await _dbConnection.CloseAsync();
    }
}

[CollectionDefinition("IntegrationTests")]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestFactory> { }