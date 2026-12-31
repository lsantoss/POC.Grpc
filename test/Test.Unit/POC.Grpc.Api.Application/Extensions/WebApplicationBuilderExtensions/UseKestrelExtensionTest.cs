extern alias Api;

using Api::POC.Grpc.Api.Application.Extensions.WebApplicationBuilderExtensions;
using Microsoft.AspNetCore.Builder;

namespace POC.Grpc.Test.Unit.POC.Grpc.Api.Application.Extensions.WebApplicationBuilderExtensions;

[TestFixture]
[TestOf(typeof(UseKestrelExtension))]
[Category("Unit")]
internal class UseKestrelExtensionTest
{
    [Test]
    [Description("Verifies that the builder is returned when the ports are valid or are not configured.")]
    [TestCaseSource(typeof(UseKestrelExtensionTestCaseSource), nameof(UseKestrelExtensionTestCaseSource.UseKestrel_ValidPorts_ShouldReturnBuilder))]
    public void UseKestrel_ValidPorts_ShouldReturnBuilder(string http1Port, string http2Port)
    {
        //Arrange
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["HTTP1_PORT"] = http1Port;
        builder.Configuration["HTTP2_PORT"] = http2Port;

        //Act
        var result = builder.UseKestrel();

        //Assert
        Assert.That(result, Is.SameAs(builder));
    }

    [Test]
    [Description("Verifies that a port that is not a number is rejected with a message that identifies it.")]
    [TestCaseSource(typeof(UseKestrelExtensionTestCaseSource), nameof(UseKestrelExtensionTestCaseSource.UseKestrel_InvalidPort_ShouldThrowFormatException))]
    public void UseKestrel_InvalidPort_ShouldThrowFormatException(string http1Port, string http2Port, string expectedMessage)
    {
        //Arrange
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["HTTP1_PORT"] = http1Port;
        builder.Configuration["HTTP2_PORT"] = http2Port;

        //Act & Assert
        var exception = Assert.Throws<FormatException>(() => builder.UseKestrel());
        Assert.That(exception.Message, Is.EqualTo(expectedMessage));
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class UseKestrelExtensionTestCaseSource
{
    public static readonly object[] UseKestrel_ValidPorts_ShouldReturnBuilder =
    [
        new object[] { "5002", "5003" },
        new object[] { null, null }
    ];

    public static readonly object[] UseKestrel_InvalidPort_ShouldThrowFormatException =
    [
        new object[] { "abc", "5003", "Invalid HTTP1 port" },
        new object[] { string.Empty, "5003", "Invalid HTTP1 port" },
        new object[] { "5002", "abc", "Invalid HTTP2 port" },
        new object[] { "5002", string.Empty, "Invalid HTTP2 port" }
    ];
}
