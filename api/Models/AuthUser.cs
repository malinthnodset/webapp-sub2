using Microsoft.AspNetCore.Identity;

// Supposed to be empty - inherits all necessary properties from the base class

namespace api.Models
{
    public class AuthUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
        public Role Role { get; set; } = Role.STUDENT;
    }
}