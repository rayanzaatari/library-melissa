using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

public class ErrorController : Controller
{
    private readonly ILogger<ErrorController> _logger;

    public ErrorController(ILogger<ErrorController> logger)
    {
        _logger = logger;
    }

    [Route("Error")]
    public IActionResult Index()
    {
        var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (feature?.Error is not null)
        {
            _logger.LogError(
                feature.Error,
                "Unhandled exception at path {Path}. TraceId: {TraceId}",
                feature.Path,
                Activity.Current?.Id ?? HttpContext.TraceIdentifier);
        }

        ViewData["TraceId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View("Error");
    }

    [Route("Error/{statusCode:int}")]
    public IActionResult Status(int statusCode)
    {
        var feature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        _logger.LogWarning(
            "HTTP {StatusCode} at path {OriginalPath}. TraceId: {TraceId}",
            statusCode,
            feature?.OriginalPath ?? HttpContext.Request.Path.Value,
            Activity.Current?.Id ?? HttpContext.TraceIdentifier);

        ViewData["TraceId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

        if (statusCode == StatusCodes.Status404NotFound)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("NotFound");
        }

        Response.StatusCode = statusCode;
        return View("Error");
    }
}