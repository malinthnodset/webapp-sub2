using Microsoft.AspNetCore.Identity;

// Supposed to be empty - inherits all necessary properties from the base class
// AuthUser owns the identity, credentials and role
// Student is still used - quiz-side profile for logged in user (both TEACHER and STUDENT)
// TODO: In the future change model name and variables to userProfile and userProfileId

namespace api.Models
{
    public class AuthUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
        public Role Role { get; set; } = Role.STUDENT;
    }
}