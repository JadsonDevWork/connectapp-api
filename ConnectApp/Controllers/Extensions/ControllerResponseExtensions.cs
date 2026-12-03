using Microsoft.AspNetCore.Mvc;
using Results;

namespace ConnectApp.Api.Controllers.Extensions
{
    public static class ControllerResponseExtensions
    {
        //public static IActionResult GetResponse(
        //    this ControllerBase controller,
        //    object? result,
        //    INotificationService? notifications = null)
        //{
        //    if (HasErrors(controller, notifications, out var errorResult))
        //        return errorResult;

        //    if (result == null)
        //        return controller.NotFound();

        //    return controller.Ok(result);
        //}

        ///* =========================
        //   POST
        //   ========================= */

        //public static IActionResult PostResponse(
        //    this ControllerBase controller,
        //    object? result,
        //    INotificationService? notifications = null)
        //{
        //    if (HasErrors(controller, notifications, out var errorResult))
        //        return errorResult;

        //    return controller.Created(string.Empty, result);
        //}

        ///* =========================
        //   PUT
        //   ========================= */

        //public static IActionResult PutResponse(
        //    this ControllerBase controller,
        //    object? result,
        //    INotificationService? notifications = null)
        //{
        //    if (HasErrors(controller, notifications, out var errorResult))
        //        return errorResult;

        //    return controller.Ok(result);
        //}

        ///* =========================
        //   DELETE
        //   ========================= */

        //public static IActionResult DeleteResponse(
        //    this ControllerBase controller,
        //    INotificationService? notifications = null)
        //{
        //    if (HasErrors(controller, notifications, out var errorResult))
        //        return errorResult;

        //    return controller.NoContent();
        //}

        ///* =========================
        //   EXCEPTION
        //   ========================= */

        //public static IActionResult ExceptionResponse(
        //    this ControllerBase controller,
        //    Exception exception)
        //{
        //    if (exception is UnauthorizedException)
        //        return controller.Unauthorized();

        //    if (exception is ForbidException)
        //        return controller.Forbid();

        //    return controller.StatusCode(500, new
        //    {
        //        message = "Erro interno"
        //    });
        //}

        ///* =========================
        //   HELPERS
        //   ========================= */

        //private static bool HasErrors(
        //    ControllerBase controller,
        //    INotificationService? notifications,
        //    out IActionResult result)
        //{
        //    result = null!;

        //    if (notifications == null || !notifications.HasErrors())
        //        return false;

        //    var errors = notifications.Errors
        //        .Select(e => new ResponseMessage
        //        {
        //            Code = e.Code,
        //            Text = e.Text
        //        })
        //        .ToList();

        //    if (errors.Any(e => e.Code == "401"))
        //    {
        //        result = controller.Unauthorized(new { messages = errors });
        //        return true;
        //    }

        //    if (errors.Any(e => e.Code == "403"))
        //    {
        //        result = controller.Forbid();
        //        return true;
        //    }

        //    result = controller.BadRequest(new { messages = errors });
        //    return true;
        //}
    }
}
