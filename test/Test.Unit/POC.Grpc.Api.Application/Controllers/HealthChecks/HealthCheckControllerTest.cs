extern alias Api;

using Api::POC.Grpc.Api.Application.Controllers.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace POC.Grpc.Test.Unit.POC.Grpc.Api.Application.Controllers.HealthChecks;

[TestFixture]
[TestOf(typeof(HealthCheckController))]
[Category("Unit")]
internal class HealthCheckControllerTest
{
    [Test]
    [Description("Verifies that each health status is returned as text, and that only an unhealthy API returns an error code.")]
    [TestCaseSource(typeof(HealthCheckControllerTestCaseSource), nameof(HealthCheckControllerTestCaseSource.Get_EachStatus_ShouldReturnCodeAndText))]
    public async Task Get_EachStatus_ShouldReturnCodeAndText(HealthStatus status, int expectedCode, string expectedText)
    {
        //Arrange
        var controller = new HealthCheckController(new FakeHealthCheckService(status));

        //Act
        var result = (ObjectResult)await controller.Get(CancellationToken.None);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(expectedCode));
            Assert.That(result.Value, Is.EqualTo(expectedText));
        }
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

// Reports a fixed status, because the API has no check that can fail.
file class FakeHealthCheckService : HealthCheckService
{
    private readonly HealthStatus _status;

    public FakeHealthCheckService(HealthStatus status)
    {
        _status = status;
    }

    public override Task<HealthReport> CheckHealthAsync(Func<HealthCheckRegistration, bool> predicate, CancellationToken cancellationToken = default) => Task.FromResult(new HealthReport(new Dictionary<string, HealthReportEntry>(), _status, TimeSpan.Zero));
}

file static class HealthCheckControllerTestCaseSource
{
    public static readonly object[] Get_EachStatus_ShouldReturnCodeAndText =
    [
        new object[] { HealthStatus.Healthy, 200, "Healthy" },
        new object[] { HealthStatus.Degraded, 200, "Degraded" },
        new object[] { HealthStatus.Unhealthy, 503, "Unhealthy" }
    ];
}
