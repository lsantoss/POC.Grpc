using Microsoft.AspNetCore.Mvc;
using POC.Grpc.App.Application.Models.Errors;
using System.Diagnostics;

namespace POC.Grpc.App.Application.Controllers.Errors;

public class ErrorController : Controller
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}