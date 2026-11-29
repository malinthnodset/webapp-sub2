using Microsoft.EntityFrameworkCore;
using api.Models;
using api.Services;
using Microsoft.AspNetCore.Identity;
using api.DTO;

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

        // Demo logins (AuthDb) - password for both: Test123!
        var userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<AuthUser>>();
        var tinaLogin = SeedUser(userManager, "Tina Teacher", "teacher@test.no", Role.TEACHER);
        var samLogin = SeedUser(userManager, "Sam Student", "student@test.no", Role.STUDENT);

        // Seed the furniture list before the early return below, so it also runs on an existing database.
        // FurnitureSeed has its own "already seeded" check, so running it on every start is safe.
        FurnitureSeed.Seed(context);

        // Everything is seeded together, so if Courses exist -> the seed has already run
        if (context.Courses.Any()) return;

        // All or nothing -> avoids a half seeded db (Sam's furniture needs a second save)
        using var transaction = context.Database.BeginTransaction();

        // create courses
        var courseOne = new Course { Name = "Web applications", Code = "ITPE3200" };
        var courseTwo = new Course { Name = "Web programming", Code = "DATA1700" };
        var courseThree = new Course { Name = "App development", Code = "DAVE3600" };

        // create the quiz-domain profiles, linked to the auth logins above
        // The teacher needs one too: it is the creator of the quizzes
        var tina = EnsureStudent(context, tinaLogin);
        var sam = EnsureStudent(context, samLogin);

        // create quiz with questions - all created by Tina
        var mvcQuiz = new Quiz
        {
            Title = "MVC basics",
            Description = "A model-view-controller quiz",
            Course = courseOne,
            CreatedByStudent = tina,
            Questions = new List<QuizQuestion>
    {
        new() { Prompt = "What does the C in MVC stand for?", CorrectAnswer = "Controller", Points = 1, Order = 1 },
        new() { Prompt = "Which keyword waits for a Task to finish?", CorrectAnswer = "await", Points = 1, Order = 2 },
        new() { Prompt = "Which HTTP method is used to delete data?", CorrectAnswer = "DELETE", Points = 2, Order = 3 },
        new() { Prompt = "What does DTO stand for?", CorrectAnswer = "Data Transfer Object", Points = 2, Order = 4 },
        new() { Prompt = "What is the responsibility of the Model in MVC?", CorrectAnswer = "To manage data and business logic", Points = 1, Order = 5 },
        new() { Prompt = "Which MVC component handles user input?", CorrectAnswer = "Controller", Points = 1, Order = 6 },
        new() { Prompt = "What is a View responsible for?", CorrectAnswer = "Displaying data to the user", Points = 1, Order = 7 },
        new() { Prompt = "Which HTTP method is commonly used to retrieve data?", CorrectAnswer = "GET", Points = 1, Order = 8 },
        new() { Prompt = "What does REST stand for?", CorrectAnswer = "Representational State Transfer", Points = 1, Order = 9 },
        new() { Prompt = "Which file is commonly used for shared Razor layouts?", CorrectAnswer = "_Layout.cshtml", Points = 1, Order = 10 }
    }
        };

        var efQuiz = new Quiz
        {
            Title = "Entity Framework",
            Description = "An EF quiz",
            Course = courseOne,
            CreatedByStudent = tina,
            Questions = new List<QuizQuestion>
    {
        new() { Prompt = "What is Entity Framework?", CorrectAnswer = "An Object Relational Mapper (ORM)", Points = 1, Order = 1 },
        new() { Prompt = "What does ORM stand for?", CorrectAnswer = "Object Relational Mapper", Points = 1, Order = 2 },
        new() { Prompt = "Which class represents a database session in EF Core?", CorrectAnswer = "DbContext", Points = 1, Order = 3 },
        new() { Prompt = "Which method saves changes to the database?", CorrectAnswer = "SaveChanges", Points = 1, Order = 4 },
        new() { Prompt = "What is a DbSet used for?", CorrectAnswer = "Representing a collection of entities", Points = 1, Order = 5 },
        new() { Prompt = "Which method retrieves all records from a DbSet?", CorrectAnswer = "ToList", Points = 1, Order = 6 },
        new() { Prompt = "What is a migration used for?", CorrectAnswer = "Updating the database schema", Points = 1, Order = 7 },
        new() { Prompt = "Which method is used to find an entity by its primary key?", CorrectAnswer = "Find", Points = 1, Order = 8 },
        new() { Prompt = "What does LINQ stand for?", CorrectAnswer = "Language Integrated Query", Points = 1, Order = 9 },
        new() { Prompt = "Which method asynchronously saves database changes?", CorrectAnswer = "SaveChangesAsync", Points = 1, Order = 10 }
    }
        };

        var reactQuiz = new Quiz
        {
            Title = "React and SPA",
            Description = "A react and SPA quiz",
            Course = courseOne,
            CreatedByStudent = tina,
            Questions = new List<QuizQuestion>
    {
        new() { Prompt = "What is React?", CorrectAnswer = "A JavaScript library for building user interfaces", Points = 1, Order = 1 },
        new() { Prompt = "What does SPA stand for?", CorrectAnswer = "Single Page Application", Points = 1, Order = 2 },
        new() { Prompt = "What is JSX?", CorrectAnswer = "A syntax extension for JavaScript", Points = 1, Order = 3 },
        new() { Prompt = "Which hook is used to manage state in a React component?", CorrectAnswer = "useState", Points = 1, Order = 4 },
        new() { Prompt = "Which hook is used for side effects?", CorrectAnswer = "useEffect", Points = 1, Order = 5 },
        new() { Prompt = "What is a React component?", CorrectAnswer = "A reusable piece of UI", Points = 1, Order = 6 },
        new() { Prompt = "What is the purpose of props?", CorrectAnswer = "To pass data between components", Points = 1, Order = 7 },
        new() { Prompt = "What is the virtual DOM?", CorrectAnswer = "A lightweight representation of the real DOM", Points = 1, Order = 8 },
        new() { Prompt = "Which command creates a new React project using Vite?", CorrectAnswer = "npm create vite", Points = 1, Order = 9 },
        new() { Prompt = "What is the purpose of React Router?", CorrectAnswer = "To handle navigation between pages", Points = 1, Order = 10 }
    }
        };

        var htmlQuiz = new Quiz
        {
            Title = "HTML and CSS",
            Description = "An HTML and CSS quiz",
            Course = courseTwo,
            CreatedByStudent = tina,
            Questions = new List<QuizQuestion>
    {
        new() { Prompt = "What does HTML stand for?", CorrectAnswer = "HyperText Markup Language", Points = 1, Order = 1 },
        new() { Prompt = "What does CSS stand for?", CorrectAnswer = "Cascading Style Sheets", Points = 1, Order = 2 },
        new() { Prompt = "Which HTML element creates a hyperlink?", CorrectAnswer = "a", Points = 1, Order = 3 },
        new() { Prompt = "Which HTML element creates a paragraph?", CorrectAnswer = "p", Points = 1, Order = 4 },
        new() { Prompt = "Which CSS property changes text color?", CorrectAnswer = "color", Points = 1, Order = 5 },
        new() { Prompt = "Which CSS property changes the background color?", CorrectAnswer = "background-color", Points = 1, Order = 6 },
        new() { Prompt = "Which HTML attribute specifies an image source?", CorrectAnswer = "src", Points = 1, Order = 7 },
        new() { Prompt = "Which CSS property controls the size of text?", CorrectAnswer = "font-size", Points = 1, Order = 8 },
        new() { Prompt = "Which HTML element creates an unordered list?", CorrectAnswer = "ul", Points = 1, Order = 9 },
        new() { Prompt = "Which CSS selector targets an element by its ID?", CorrectAnswer = "#", Points = 1, Order = 10 }
    }
        };

        context.Courses.AddRange(courseOne, courseTwo, courseThree);
        context.Quizzes.AddRange(mvcQuiz, efQuiz, reactQuiz, htmlQuiz);
        context.SaveChanges(); // saved first: the grading service needs the question ids and Sam's id

        // Demo history for Sam, through the real grading service (it also unlocks his furniture)
        var quizService = serviceScope.ServiceProvider.GetRequiredService<IQuizService>();
        TakeQuiz(quizService, mvcQuiz, sam, new() { [7] = "POST" });   // 11/12 points
        TakeQuiz(quizService, efQuiz, sam, new()                       // 5/10 points
        {
            [4] = "A table",
            [6] = "Changing data in the database",
            [7] = "First",
            [8] = "LINQ",
            [9] = "SaveChanges"
        });
        TakeQuiz(quizService, htmlQuiz, sam, new()                      // 3/10 points
        {
            [1] = "CSS",
            [2] = "link",
            [3] = "paragraph",
            [5] = "background",
            [6] = "source",
            [8] = "ol",
            [9] = "."
        });

        transaction.Commit();
    }

    // Helper method - seed Auth. Returns the login, so the profile can be linked to it.
    private static AuthUser SeedUser(UserManager<AuthUser> userManager, string name, string email, Role role)
    {
        var existing = userManager.FindByEmailAsync(email).GetAwaiter().GetResult();
        if (existing != null) return existing; // already seeded

        var user = new AuthUser { Name = name, UserName = email, Email = email, Role = role };
        var result = userManager.CreateAsync(user, "Test123!").GetAwaiter().GetResult();

        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        return user;
    }

    // Helper method - the quiz-domain profile linked to a login (reuses it if it exists)
    private static Student EnsureStudent(QuizDbContext context, AuthUser login) =>
        context.Students.FirstOrDefault(s => s.AuthUserId == login.Id)
        ?? context.Students.Add(new Student { Name = login.Name, AuthUserId = login.Id }).Entity;

    // Takes a quiz as the student through the real grading service, so the attempt, the result and the
    // furniture unlock are exactly what the app produces. Every question is answered correctly, except
    // those in "wrongAnswers" (0-based question index -> wrong answer).
    private static void TakeQuiz(IQuizService quizService, Quiz quiz, Student student, Dictionary<int, string> wrongAnswers)
    {
        var submission = new SubmitQuizAttemptDto
        {
            QuizId = quiz.Id,
            Answers = quiz.Questions.OrderBy(q => q.Order).Select((question, index) => new SubmitQuizAnswerDto
            {
                QuestionId = question.Id,
                SubmittedAnswer = wrongAnswers.TryGetValue(index, out var wrong) ? wrong : question.CorrectAnswer
            }).ToList()
        };

        var result = quizService.GradeQuizAsync(quiz.Id, submission, student.Id).GetAwaiter().GetResult();
        if (result is null)
            throw new InvalidOperationException($"Could not seed an attempt for quiz '{quiz.Title}'");
    }

}