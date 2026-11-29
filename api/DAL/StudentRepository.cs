using Microsoft.EntityFrameworkCore;
using api.Models;

namespace api.DAL;

public class StudentRepository : IStudentRepository
{
    private readonly QuizDbContext _db;
    private readonly ILogger<StudentRepository> _logger;

    public StudentRepository(QuizDbContext db, ILogger<StudentRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    // Find existing student in db, or create if they don't already exist
    // ensures ebery AuthUser has a corresponding student record in db
    public async Task<int> GetOrCreateIdForAuthUserAsync(AuthUser user)
    {
        // Check if user already exists
        var existingId = await _db.Students
            .Where(s => s.AuthUserId == user.Id) // match auth id and student id in db
            .Select(s => (int?)s.Id) // retireve just id, not whole object
            .FirstOrDefaultAsync();
        if (existingId is int id) return id;

        // if no student exists - create a new object
        var student = new Student { AuthUserId = user.Id, Name = user.Name };
        _db.Students.Add(student);

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation("[StudentRepository] Student {StudentId} created for login {AuthUserId}", student.Id, user.Id);
            return student.Id;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[StudentRepository] Failed to create student for login {AuthUserId}", user.Id);
            throw;
        }
    }
}