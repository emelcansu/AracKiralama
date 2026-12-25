using Microsoft.AspNetCore.Identity;

namespace AracKiralama.Data;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";
}
