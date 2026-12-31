using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POC.Grpc.App.Application.Controllers.Errors;
using POC.Grpc.App.Application.Models.Errors;
using System.Diagnostics;

namespace POC.Grpc.Test.Unit.POC.Grpc.App.Application.Controllers.Errors;

[TestFixture]
[TestOf(typeof(ErrorController))]
[Category("Unit")]
internal class ErrorControllerTest
{
    [Test]
    [Description("Verifies that the request id is the id of the current activity when there is one.")]
    public void Error_WithCurrentActivity_ShouldReturnActivityId()
    {
        //Arrange
        using var activity = new Activity("test").Start();
        using var controller = new ErrorController
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { TraceIdentifier = "trace-1" } }
        };

        //Act
        var result = (ViewResult)controller.Error();

        //Assert
        Assert.That(((ErrorViewModel)result.Model).RequestId, Is.EqualTo(activity.Id));
    }

    [Test]
    [Description("Verifies that the request id is the trace identifier of the request when there is no current activity.")]
    public void Error_WithoutCurrentActivity_ShouldReturnTraceIdentifier()
    {
        //Arrange
        Activity.Current = null;
        using var controller = new ErrorController
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { TraceIdentifier = "trace-1" } }
        };

        //Act
        var result = (ViewResult)controller.Error();

        //Assert
        Assert.That(((ErrorViewModel)result.Model).RequestId, Is.EqualTo("trace-1"));
    }
}
