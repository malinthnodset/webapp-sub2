using System.ComponentModel.DataAnnotations;

namespace api.Models;

// Quiz-domain profile of a logged-in user, for both STUDENT and TEACHER.
// Identity, credentials and role live in AuthUser (AuthDb); AuthUserId links the two.
// Quizzes, attempts and furniture reference this row to keep real foreign keys inside Quiz.db.
public class Student
{
	public int Id { get; set; } // set by DB

	[Required(ErrorMessage = "Name cannot be empty")]
	public string Name { get; set; } = string.Empty;

	// AuthUser.Id (AuthDb). Null for seeded students without a login.
	// Not a foreign key - the users are in another database. Auth has email and role
	public string? AuthUserId { get; set; }

	// Connect to the quizzes they have created and taken - nav properties
	public virtual ICollection<Quiz> CreatedQuizzes { get; set; } = new List<Quiz>();
	public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();

	// TODO: (optional) add a variable for faculty so a student only gets suggested courses belonging to their faculty
	// or only get access to courses they have registered for exam for
}
