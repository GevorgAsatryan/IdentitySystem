using Microsoft.AspNetCore.Identity;

namespace IdentitySystem
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName = "";
    }
}
