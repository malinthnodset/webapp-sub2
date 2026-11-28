using Microsoft.AspNetCore.Identity;

// Supposed to be empty - inherits all necessary properties from the base class

namespace api.Models
{
    public class AuthUser : IdentityUser
    {
        public Role role { get; set; }
    }
}