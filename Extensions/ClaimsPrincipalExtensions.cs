using System.Security.Claims;

namespace KeycloakTasks.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string GetUserId(this ClaimsPrincipal user) =>
        user.FindFirstValue("sub")
        ?? user.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? string.Empty;

    public static string GetDisplayName(this ClaimsPrincipal user) =>
        user.FindFirstValue("name")
        ?? user.FindFirstValue("preferred_username")
        ?? user.Identity?.Name
        ?? user.GetUserId();
}
