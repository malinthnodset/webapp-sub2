using api.DTO;

namespace api.Services;

public interface IQuizService // Keeps quiz actions independent of data storage
{
    Task<QuizResultDto?> GradeQuizAsync(int quizId, SubmitQuizAttemptDto submission, int studentId); // Returns null for invalid IDs
    Task<QuizResultDto?> GetLatestResultAsync(int quizId, int studentId); // dashboard: null = no attempt yet
}