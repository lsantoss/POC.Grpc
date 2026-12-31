extern alias Api;

using Api::POC.Grpc.Api.Application.Extensions.ServiceCollectionExtensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace POC.Grpc.Test.Unit.POC.Grpc.Api.Application.Extensions.ServiceCollectionExtensions;

[TestFixture]
[TestOf(typeof(AddSwaggerGenExtension))]
[Category("Unit")]
internal class AddSwaggerGenExtensionTest
{
    [Test]
    [Description("Verifies that the document of version 1 is registered with the name of the API and the notice about its gRPC services.")]
    public void AddSwaggerGen_WithoutParameters_ShouldRegisterDocument()
    {
        //Arrange
        var services = new ServiceCollection();

        //Act
        AddSwaggerGenExtension.AddSwaggerGen(services);

        //Assert
        using var provider = services.BuildServiceProvider();
        var document = provider.GetRequiredService<IOptions<SwaggerGenOptions>>().Value.SwaggerGeneratorOptions.SwaggerDocs["v1"];
        using (Assert.EnterMultipleScope())
        {
            Assert.That(document.Title, Is.EqualTo("POC.Grpc.Api.Application"));
            Assert.That(document.Version, Is.EqualTo("v1"));
            Assert.That(document.Description, Does.Contain("gRPC reflection"));
        }
    }
}
