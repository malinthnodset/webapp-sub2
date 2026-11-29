using System.ComponentModel.DataAnnotations;

namespace api.Models;

public class Student
{
	public int Id { get; set; } // set by DB

	[Required(ErrorMessage = "Firstname cannot be empty")]
	public string Name { get; set; } = string.Empty;

	[Required(ErrorMessage = "Email cannot be empyt"), EmailAddress]
	public string Email { get; set; } = string.Empty;

	[Required(ErrorMessage = "Choose a role")]
	public Role Role { get; set; }

	// Connect to the quizzes they have created and taken - nav properties
	public virtual ICollection<Quiz> CreatedQuizzes { get; set; } = new List<Quiz>();
	public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();

	// TODO: (optional) add a variable for faculty so a student only gets suggested courses belonging to their faculty
	// or only get access to courses they have registered for exam for
}
