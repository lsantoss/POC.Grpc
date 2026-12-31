extern alias Api;

using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using Grpc.Reflection.V1;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using static Grpc.Reflection.V1.ServerReflection;
using static POC.Grpc.Client.Lib.Protos.Customers.Services.CustomerService;

namespace POC.Grpc.Test.Integration.POC.Grpc.Api.Application;

[TestFixture]
[TestOf(typeof(Api::Program))]
[Category("Integration")]
internal class ProgramTest
{
    [Test]
    [Description("Verifies that the health check reports a healthy application.")]
    public async Task HealthCheck_RunningApplication_ShouldReturnHealthy()
    {
        //Arrange
        await using var factory = new WebApplicationFactory<Api::Program>();
        using var client = factory.CreateClient();

        //Act
        var status = await client.GetStringAsync("/v1/HealthCheck");

        //Assert
        Assert.That(status, Is.EqualTo("Healthy"));
    }

    [Test]
    [Description("Verifies that the API, which only has HTTP ports, does not redirect to HTTPS even when an HTTPS port is configured.")]
    public async Task HealthCheck_ConfiguredHttpsPort_ShouldNotRedirect()
    {
        //Arrange
        await using var factory = new WebApplicationFactory<Api::Program>();
        await using var server = factory.WithWebHostBuilder(builder => builder.UseSetting("HTTPS_PORT", "5001"));
        using var client = server.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        //Act
        using var response = await client.GetAsync("/v1/HealthCheck");

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    [Description("Verifies that the Swagger page and its document are available.")]
    [TestCaseSource(typeof(ProgramTestCaseSource), nameof(ProgramTestCaseSource.Swagger_EachAddress_ShouldReturnContent))]
    public async Task Swagger_EachAddress_ShouldReturnContent(string url, string expectedContent)
    {
        //Arrange
        await using var factory = new WebApplicationFactory<Api::Program>();
        using var client = factory.CreateClient();

        //Act
        var content = await client.GetStringAsync(url);

        //Assert
        Assert.That(content, Does.Contain(expectedContent));
    }

    [Test]
    [Description("Verifies that gRPC reflection lists the service of the customers.")]
    public async Task Reflection_ListServices_ShouldReturnCustomerService()
    {
        //Arrange
        await using var factory = new WebApplicationFactory<Api::Program>();
        using var channel = GrpcChannel.ForAddress("http://localhost", new GrpcChannelOptions { HttpHandler = factory.Server.CreateHandler() });
        using var call = new ServerReflectionClient(channel).ServerReflectionInfo();

        //Act
        await call.RequestStream.WriteAsync(new ServerReflectionRequest { ListServices = string.Empty });
        await call.ResponseStream.MoveNext(CancellationToken.None);
        await call.RequestStream.CompleteAsync();

        //Assert
        Assert.That(call.ResponseStream.Current.ListServicesResponse.Service.Select(x => x.Name), Does.Contain("poc.customers.v1.CustomerService"));
    }

    [Test]
    [Description("Verifies that one port answers HTTP/1.1 requests and the other one answers gRPC requests, on a real server.")]
    public async Task Ports_RealServer_ShouldAnswerEachProtocol()
    {
        //Arrange
        await using var factory = new WebApplicationFactory<Api::Program>();
        await using var server = factory.WithWebHostBuilder(builder => builder.UseSetting("HTTP1_PORT", "0").UseSetting("HTTP2_PORT", "0"));
        server.UseKestrel();
        server.StartServer();

        var ports = server.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>().Addresses.Select(x => new Uri(x).Port).ToList();
        using var http1Client = new HttpClient();
        using var channel = GrpcChannel.ForAddress($"http://localhost:{ports[1]}");

        //Act
        var status = await http1Client.GetStringAsync($"http://localhost:{ports[0]}/v1/HealthCheck");
        var customers = await new CustomerServiceClient(channel).ListAsync(new Empty());

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(ports, Has.Count.EqualTo(2));
            Assert.That(status, Is.EqualTo("Healthy"));
            Assert.That(customers.Items, Is.Not.Null);
        }
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class ProgramTestCaseSource
{
    public static readonly object[] Swagger_EachAddress_ShouldReturnContent =
    [
        new object[] { "/index.html", "swagger-ui" },
        new object[] { "/swagger/v1/swagger.json", "\"title\": \"POC.Grpc.Api.Application\"" },
        new object[] { "/swagger/v1/swagger.json", "\"/v1/HealthCheck\"" }
    ];
}
