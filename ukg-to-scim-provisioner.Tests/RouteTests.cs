using Microsoft.AspNetCore.Mvc.Testing;

namespace ukg_to_scim_provisioner.Tests;

public class RouteTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public RouteTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task OverviewRouteRenders()
    {
        var client = _factory.CreateClient();
        var html = await client.GetStringAsync("/");

        Assert.Contains("Bridge workforce events into SCIM actions without hiding the review trail.", html);
    }

    [Fact]
    public async Task SummaryApiReturnsExpectedPayload()
    {
        var client = _factory.CreateClient();
        var json = await client.GetStringAsync("/api/dashboard/summary");

        Assert.Contains("\"eventsInWindow\":4", json);
    }
}
