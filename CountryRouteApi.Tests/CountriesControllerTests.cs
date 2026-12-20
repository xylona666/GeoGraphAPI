using CountryRouteApi.Controllers;
using CountryRouteApi.Infrastructure;
using CountryRouteApi.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace CountryRouteApi.Tests;

public class CountriesControllerTests
{
    private readonly CountriesController _controller = new(new RouteService(new Graph()));

    [Theory]
    [InlineData("P4N")]
    [InlineData("PA")]
    [InlineData("P-N")]
    public void MalformedCode_Returns400(string code)
    {
        Assert.IsType<BadRequestObjectResult>(_controller.GetRoute(code));
    }

    [Fact]
    public void UnknownCountry_Returns404()
    {
        Assert.IsType<NotFoundObjectResult>(_controller.GetRoute("FRA"));
    }

    [Fact]
    public void KnownCountry_Returns200()
    {
        Assert.IsType<OkObjectResult>(_controller.GetRoute("pan"));
    }
}
