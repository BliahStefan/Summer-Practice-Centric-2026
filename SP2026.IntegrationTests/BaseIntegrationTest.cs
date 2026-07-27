using SP2026.Infrastructure.Entities;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using SP2026.Infrastructure;

namespace SP2026.IntegrationTests;

[Collection("IntegrationTests")]
public abstract class BaseIntegrationTest : IAsyncLifetime
{
    protected readonly IntegrationTestFactory Factory;
    protected readonly HttpClient HttpClient;
    protected readonly IServiceScope Scope;
    protected readonly MyDbContext DbContext;

    protected BaseIntegrationTest(IntegrationTestFactory factory)
    {
        Factory = factory;
        HttpClient = factory.CreateClient();
        Scope = factory.Services.CreateScope();
        DbContext = Scope.ServiceProvider.GetRequiredService<MyDbContext>();
    }

    public async Task InitializeAsync()
    {
        await Factory.ResetDatabaseAsync();
    }

    public async Task DisposeAsync()
    {
        Scope.Dispose();
        await Task.CompletedTask;
       
    }
}