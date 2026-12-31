extern alias Api;

using Grpc.Net.Client;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using static POC.Grpc.Client.Lib.Protos.Customers.Services.CustomerService;

namespace POC.Grpc.Test.E2E;

[SetUpFixture]
internal class BrowserSetUp
{
    private static WebApplicationFactory<Api::Program> _apiFactory;
    private static WebApplicationFactory<Program> _appFactory;
    private static GrpcChannel _channel;
    private static IPlaywright _playwright;

    public static IBrowser Browser { get; private set; }

    public static CustomerServiceClient Customers { get; private set; }

    public static string BaseUrl => _appFactory.ClientOptions.BaseAddress.ToString();

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _apiFactory = new WebApplicationFactory<Api::Program>().WithWebHostBuilder(builder => builder.UseSetting("HTTP1_PORT", "0").UseSetting("HTTP2_PORT", "0"));
        _apiFactory.UseKestrel();
        _apiFactory.StartServer();

        var addresses = _apiFactory.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>().Addresses;
        var grpcAddress = $"http://localhost:{new Uri(addresses.Last()).Port}";

        _channel = GrpcChannel.ForAddress(grpcAddress);
        Customers = new CustomerServiceClient(_channel);

        _appFactory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.UseUrls("http://127.0.0.1:0").UseSetting("GrpcApiUrl", grpcAddress));
        _appFactory.UseKestrel();
        _appFactory.StartServer();

        _playwright = await Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync();
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (Browser != null)
            await Browser.DisposeAsync();

        _playwright?.Dispose();

        if (_appFactory != null)
            await _appFactory.DisposeAsync();

        _channel?.Dispose();

        if (_apiFactory != null)
            await _apiFactory.DisposeAsync();
    }
}
