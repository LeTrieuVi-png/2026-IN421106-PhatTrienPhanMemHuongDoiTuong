using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EduHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace EduHub.Tests.Integration;

public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("JwtSettings:Secret", "test-only-secret-key-at-least-32-characters");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<EduHubDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<EduHubDbContext>>();
            services.AddDbContext<EduHubDbContext>(o => o.UseInMemoryDatabase(_dbName));
        });
    }
}

public class ClubsApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<HttpClient> AdminClientAsync()
    {
        var client = factory.CreateClient();
        var res = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "admin@eduhub.local", password = "Admin@123" });
        res.EnsureSuccessStatusCode();
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", json.GetProperty("accessToken").GetString());
        return client;
    }

    [Fact]
    public async Task GetClubs_Returns200()
    {
        var client = await AdminClientAsync();
        var res = await client.GetAsync("/api/clubs");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Fact]
    public async Task CreateClub_Returns201()
    {
        var client = await AdminClientAsync();
        var res = await client.PostAsJsonAsync("/api/clubs",
            new { name = "Robot Club", description = "Robotics" });
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
    }

    [Fact]
    public async Task GetClub_UnknownId_Returns404()
    {
        var client = await AdminClientAsync();
        var res = await client.GetAsync($"/api/clubs/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task Healthz_Returns200()
    {
        var res = await factory.CreateClient().GetAsync("/healthz");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }
}