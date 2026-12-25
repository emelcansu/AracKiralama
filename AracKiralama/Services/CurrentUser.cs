using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace AracKiralama.Services;

public class CurrentUser(AuthenticationStateProvider auth)
{
    public async Task<string> IdAsync()
    {
        var user = (await auth.GetAuthenticationStateAsync()).User;
        return user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Giriş yapmalısınız.");
    }

    public async Task RequireAdminAsync()
    {
        var user = (await auth.GetAuthenticationStateAsync()).User;
        if (!user.IsInRole("Admin"))
            throw new UnauthorizedAccessException("Bu işlem için yönetici olmalısınız.");
    }
}
