using Microsoft.AspNetCore.Identity;

namespace dotnet_store.Models.Identity
{
    public class AppUser : IdentityUser<int>
    {
                public string AdSoyad { get; set; } = string.Empty;
    }
}
