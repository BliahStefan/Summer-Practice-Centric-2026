using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Respawn;
using SP2026.Infrastructure;
using System.Data.Common;
using System.Security.Claims;
using Xunit;

namespace SP2026.IntegrationTests;
public class UserId
{
    public static Guid userId = Guid.NewGuid();
}
public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
    private DbConnection _dbConnection = null!;
    private Respawner _respawner = null!;
    

    public string ConnectionString { get; set; } = "Server=.;Database=SP2026_Test;Trusted_Connection=True;TrustServerCertificate=True";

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
                new ClaimsPrincipal(new ClaimsIdentity(
                    [
                        new Claim(ClaimTypes.NameIdentifier, UserId.userId.ToString()),
                    new Claim(ClaimTypes.Role, "Admin")
                    ],
                    "Test")),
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
        SqlConnection.ClearAllPools(); 

        using (var scope = Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<MyDbContext>();
            await dbContext.Database.MigrateAsync();
        }

        _dbConnection = new SqlConnection(ConnectionString);
        await _dbConnection.OpenAsync();

        _respawner = await Respawner.CreateAsync(_dbConnection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            SchemasToInclude = ["dbo"],
            TablesToIgnore = [new Respawn.Graph.Table("dbo", "__EFMigrationsHistory")]

        });
    }

    public async Task ResetDatabaseAsync()
    {
        await _respawner.ResetAsync(_dbConnection);
    }

    public new async Task DisposeAsync()
    {
        if (_dbConnection is not null)
        {
            await _dbConnection.CloseAsync();
            await _dbConnection.DisposeAsync();
        }

        SqlConnection.ClearAllPools();
    }
}

[CollectionDefinition("IntegrationTests")]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestFactory> { }