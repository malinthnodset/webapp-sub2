using api.Models;

namespace api.DAL;

public interface IStudentRepository
{
    // Find existing student in db, or create if they don't already exist
    // ensures ebery AuthUser has a corresponding student record in db
    Task<int> GetOrCreateIdForAuthUserAsync(AuthUser user);
}