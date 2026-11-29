using api.Models;

namespace api.DAL;

public interface IQuizRepository
{
    Task<IEnumerable<Quiz>> GetAllQuizzes();
    Task<Quiz?> GetQuizById(int id);
    Task<bool> Create(Quiz quiz);
    Task<bool> Update(Quiz quiz);
    Task<bool> Delete(int id);
    
    
    // Related to taking a quiz:
    Task<Quiz?> GetQuizForTakingAsync(int id);
    Task AddAttemptAsync(QuizAttempt attempt); // add a new attempt to the database
    Task<IReadOnlyList<QuizAttempt>> GetAttemptsForStudentAsync(int quizId, int studentId); // get all attempts for a given student and quiz (check if they have already taken it)
    Task<QuizAttempt?> GetLatestAttemptWithAnswersAsync(int quizId, int studentId); // dashboard: get the latest attempt for a given student and quiz, including the answers they gave (to show their best score and completion status)
    
// Related to editing a quiz:
    Task<bool> HasAttemptsAsync(int quizId); // true if at least one student has taken the quiz
    Task<bool> ReplaceQuestionsAsync(int quizId, List<QuizQuestion> newQuestions); // only used when no one has taken it
}