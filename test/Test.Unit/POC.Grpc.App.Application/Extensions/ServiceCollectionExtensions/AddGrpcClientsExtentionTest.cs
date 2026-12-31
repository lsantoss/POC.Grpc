using Grpc.Net.ClientFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using POC.Grpc.App.Application.Extensions.ServiceCollectionExtensions;
using static POC.Grpc.Client.Lib.Protos.Customers.Services.CustomerService;

namespace POC.Grpc.Test.Unit.POC.Grpc.App.Application.Extensions.ServiceCollectionExtensions;

[TestFixture]
[TestOf(typeof(AddGrpcClientsExtention))]
[Category("Unit")]
internal class AddGrpcClientsExtentionTest
{
    [Test]
    [Description("Verifies that the client of customers is registered with the address of the configuration.")]
    public void AddGrpcClients_ConfiguredAddress_ShouldRegisterClient()
    {
        //Arrange
        var configuration = new ConfigurationBuilder().AddInMemoryCollection([new("GrpcApiUrl", "http://localhost:5003")]).Build();
        var services = new ServiceCollection();

        //Act
        services.AddGrpcClients(configuration);

        //Assert
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptionsMonitor<GrpcClientFactoryOptions>>().Get(nameof(CustomerServiceClient));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(provider.GetRequiredService<CustomerServiceClient>(), Is.Not.Null);
            Assert.That(options.Address, Is.EqualTo(new Uri("http://localhost:5003")));
        }
    }
}
