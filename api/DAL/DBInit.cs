using Microsoft.EntityFrameworkCore;
using api.Models;
using Microsoft.AspNetCore.Identity;

namespace api.DAL;

// Seed test data for development environment 
public static class DBInit
{
    public static void Seed(IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices.CreateScope();
        var context = serviceScope.ServiceProvider.GetRequiredService<QuizDbContext>();

        // Migration - creates/updates the schema
        context.Database.Migrate();

        // Migrate auth db at startup
        serviceScope.ServiceProvider.GetRequiredService<AuthDbContext>().Database.Migrate();

        var userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<AuthUser>>();
        // NOTE: these login accounts are not linked to the Student rows below yet.
        // Until Student gets an AuthUserId, all quiz/furniture data is attributed to Student Id 1.
        SeedUser(userManager, "Tina Teacher", "teacher@test.no", Role.TEACHER);
        SeedUser(userManager, "Sam Student", "student@test.no", Role.STUDENT);

        // Seed the furniture list before the early return below, so it also runs on an existing database.
        // FurnitureSeed has its own "already seeded" check, so running it on every start is safe.
        FurnitureSeed.Seed(context);

        // Everything is seeded together, so if Courses exist -> the seed has already run
        if (context.Courses.Any()) return;

        // create courses
        var testCourse = new Course { Name = "Test course", Code = "TEST1001" };
        var webCourse = new Course { Name = "Web applications", Code = "ITPE3200" };

        // create students
        var alice = new Student { Name = "Alice Hansen", Email = "alice@hansen.no" };
        var bob = new Student { Name = "Bob Johansen", Email = "bob@johansen.no" };

        // create quiz with questions
        context.Quizzes.AddRange(
            new Quiz
            {
                Title = "Test",
                Description = "A test quiz",
                Course = testCourse,
                CreatedByStudent = alice,
                Questions = new List<QuizQuestion>
                {
                    // questions
                    new() { Prompt = "A", CorrectAnswer = "A", Points = 1, Order = 1 },
                    new() { Prompt = "B", CorrectAnswer = "B", Points = 1, Order = 2 },
                    new() { Prompt = "123", CorrectAnswer = "123", Points = 1, Order = 3 }
                }
            },
            new Quiz
            {
                Title = "Web basics Quiz",
                Description = "A short introduction to web development.",
                Course = webCourse,
                CreatedByStudent = bob,
                Questions = new List<QuizQuestion>
                {
                    new() { Prompt = "What does HTTP stand for?", CorrectAnswer = "Hypertext Transfer Protocol", Points = 1, Order = 1 },
                    new() { Prompt = "What does HTML stand for?", CorrectAnswer = "Hypertext Markup Language", Points = 1, Order = 2 },
                    new() { Prompt = "Which language is commonly used to add interactivity to webpages?", CorrectAnswer = "JavaScript", Points = 1, Order = 3 },
                    new() { Prompt = "What does CSS stand for?", CorrectAnswer = "Cascading Style Sheets", Points = 1, Order = 4 },
                    new() { Prompt = "Which HTTP method is commonly used to retrieve data?", CorrectAnswer = "GET", Points = 1, Order = 5 },
                    new() { Prompt = "Which HTTP method is commonly used to submit data?", CorrectAnswer = "POST", Points = 1, Order = 6 }
                }
            });

        // EF inserts the courses and students (found through the quizzes),
        // then the quizzes, then the questions, in the right order, in a single transaction -> avoids half seeded db
        context.SaveChanges();
    }

    // Helper method - seed Auth
    private static void SeedUser(UserManager<AuthUser> userManager, string name, string email, Role role)
    {
        if (userManager.FindByEmailAsync(email).GetAwaiter().GetResult() != null) return; // already seeded

        var result = userManager.CreateAsync(
            new AuthUser { Name = name, UserName = email, Email = email, Role = role },
            "Test123!").GetAwaiter().GetResult();

        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
    }
}