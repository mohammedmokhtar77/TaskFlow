using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Domain.Entities; // ASSUMPTION: adjust to the namespace that contains ApplicationUser.

namespace TaskFlow.Web.ViewComponents;

public sealed class CurrentUserViewModel
{
    public bool IsAuthenticated { get; init; }
    public string DisplayName { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string Initials { get; init; } = "?";
}

/// <summary>
/// Supplies the signed-in user's display data to the layout so Razor views
/// never talk to the database or hardcode a name.
/// </summary>
public sealed class CurrentUserViewComponent : ViewComponent
{
    private readonly UserManager<ApplicationUser> _userManager;

    public CurrentUserViewComponent(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (UserClaimsPrincipal.Identity?.IsAuthenticated != true)
        {
            return View(new CurrentUserViewModel());
        }

        var user = await _userManager.GetUserAsync(UserClaimsPrincipal);

        var displayName = !string.IsNullOrWhiteSpace(user?.FullName)
            ? user!.FullName.Trim()
            : UserClaimsPrincipal.Identity?.Name ?? "Account";

        return View(new CurrentUserViewModel
        {
            IsAuthenticated = true,
            DisplayName = displayName,
            Email = user?.Email,
            Initials = BuildInitials(displayName)
        });
    }

    private static string BuildInitials(string name)
    {
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return parts.Length switch
        {
            0 => "?",
            1 => char.ToUpperInvariant(parts[0][0]).ToString(),
            _ => string.Concat(char.ToUpperInvariant(parts[0][0]), char.ToUpperInvariant(parts[^1][0]))
        };
    }
}