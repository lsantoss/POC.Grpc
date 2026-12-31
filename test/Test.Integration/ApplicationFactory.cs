extern alias Api;

using Grpc.Net.Client;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using static POC.Grpc.Client.Lib.Protos.Customers.Services.CustomerService;

namespace POC.Grpc.Test.Integration;

internal sealed class ApplicationFactory : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly GrpcChannel _channel;

    public ApplicationFactory()
    {
        Api = new WebApplicationFactory<Api::Program>();
        _channel = GrpcChannel.ForAddress("http://localhost", new GrpcChannelOptions { HttpHandler = Api.Server.CreateHandler() });
        Customers = new CustomerServiceClient(_channel);
        _factory = new WebApplicationFactory<Program>();
        App = CreateApp(_factory, () => Api.Server.CreateHandler());
    }

    public WebApplicationFactory<Api::Program> Api { get; }

    public WebApplicationFactory<Program> App { get; }

    public CustomerServiceClient Customers { get; }

    public static WebApplicationFactory<Program> CreateApp(WebApplicationFactory<Program> factory, Func<HttpMessageHandler> createHandler)
    {
        return factory.WithWebHostBuilder(builder => builder
            .UseSetting("GrpcApiUrl", "http://localhost")
            .ConfigureTestServices(services => services.AddGrpcClient<CustomerServiceClient>().ConfigurePrimaryHttpMessageHandler(createHandler)));
    }

    public void Dispose()
    {
        App.Dispose();
        _factory.Dispose();
        _channel.Dispose();
        Api.Dispose();
    }
}
