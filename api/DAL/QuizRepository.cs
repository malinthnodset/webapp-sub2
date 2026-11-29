using Microsoft.EntityFrameworkCore;
using api.Models;

namespace api.DAL;

public class QuizRepository : IQuizRepository
{
    private readonly QuizDbContext _db;
    private readonly ILogger<QuizRepository> _logger;

    public QuizRepository(QuizDbContext db, ILogger<QuizRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IEnumerable<Quiz>> GetAllQuizzes()
    {
        try
        {
            return await _db.Quizzes
            .Include(quiz => quiz.Course)
            .Include(quiz => quiz.Questions)
            .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[QuizRepository] quizzes ToListAsync() failed when GetAll(), error message: {e}", e.Message);
            throw;
        }
    }

    public async Task<Quiz?> GetQuizById(int id)
    {
        try
        {
            return await _db.Quizzes.FindAsync(id);
        }
        catch (Exception e)
        {
            _logger.LogError("[QuizRepository] quiz FindAsync(id) failed when GetQuizById for QuizId {QuizId:0000}, error message:", e.Message);
            throw;
        }
    }

    // Creates and saves a quiz. Database errors propagate to the caller.
    public async Task<bool> Create(Quiz quiz)
    {
        try
        {
            _db.Quizzes.Add(quiz);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[QuizRepository] quiz creation failed for quiz {@quiz}, error message:", e.Message);
            throw;
        }
    }

    // Updates and saves a quiz. Database errors propagate to the caller.
    public async Task<bool> Update(Quiz quiz)
    {
        try
        {
            var existingQuiz = await _db.Quizzes.FindAsync(quiz.Id);
            if (existingQuiz is null)
            {
                return false;
            }

            _db.Quizzes.Update(existingQuiz);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[QuizRepository] failed to update quiz of QuizId {@Id}, error message {e}:", quiz.Id, e.Message);
            throw;
        }
    }

    // searches for quiz by it's ID, if it doesn't exist it returns false
    // if it exists, it is deleted and the changes saved
    public async Task<bool> Delete(int Id)
    {
        try
        {
            var existingQuiz = await _db.Quizzes.FindAsync(Id);
            if (existingQuiz is null)
            {
                return false;
            }

            _db.Quizzes.Remove(existingQuiz);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Failed to delete quiz {QuizId}", Id);
            throw;
        }
    }

    // TAKE QUIZ METHODS
    public async Task<Quiz?> GetQuizForTakingAsync(int Id)
    {
        try
        {
            return await _db.Quizzes
                .AsNoTracking()
                .Include(quiz => quiz.Course)
                .Include(quiz => quiz.Questions.OrderBy(question => question.Order))
                .SingleOrDefaultAsync(quiz => quiz.Id == Id);
        }
        catch (Exception e)
        {
            _logger.LogError("[QuizRepository] Could not get quiz {@Id} for taking, error message; {e}", Id, e.Message);
            throw;
        }
    }

    // Saves a quiz attempt to the db
    public async Task AddAttemptAsync(QuizAttempt attempt)
    {
        try
        {
            _db.QuizAttempts.Add(attempt);
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[QuizRepository] Could not add the quiz attempt for quiz {@QuizId}, error message: {@e}", attempt.QuizId, e.Message);
            throw;
        }
    }

    // Pulls student attempt history by studentId and quizId
    public async Task<IReadOnlyList<QuizAttempt>> GetAttemptsForStudentAsync(int quizId, int studentId)
    {
        try
        {
            return await _db.QuizAttempts
                .AsNoTracking()
                .Where(attempt => attempt.QuizId == quizId && attempt.StudentId == studentId)
                .Include(attempt => attempt.Result)
                .OrderBy(attempt => attempt.CompletedAt)
                .ThenBy(attempt => attempt.Id)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[QuizRepository] GetAttemptsForStudent for quiz {@quizId} failed, error message: {@e}", quizId, e.Message);
            throw;
        }
    }
    // Dashboard: Get the latest completed attempt with everything the result page needs
    public async Task<QuizAttempt?> GetLatestAttemptWithAnswersAsync(int quizId, int studentId)
    {
        try
        {
            return await _db.QuizAttempts
                .AsNoTracking()
                .Where(a => a.QuizId == quizId && a.StudentId == studentId
                            && a.CompletedAt != null && a.Result != null)
                .Include(a => a.Result)
                .Include(a => a.Quiz).ThenInclude(q => q.Course)
                .Include(a => a.Answers).ThenInclude(x => x.QuizQuestion)
                .OrderByDescending(a => a.CompletedAt)
                .ThenByDescending(a => a.Id)
                .FirstOrDefaultAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[QuizRepository] GetLatestAttemptWithAnswers for quiz {@quizId} failed, error message: {@e}", quizId, e.Message);
            throw;
        }
    }
    // EDIT QUIZ METHODS
    // True if at least one student has taken this quiz (used to lock the questions when editing)
    public async Task<bool> HasAttemptsAsync(int quizId)
    {
        try
        {
            return await _db.QuizAttempts.AnyAsync(attempt => attempt.QuizId == quizId);
        }
        catch (Exception e)
        {
            _logger.LogError("[QuizRepository] HasAttempts for quiz {@quizId} failed, error message: {@e}", quizId, e.Message);
            throw;
        }
    }

    // Replaces all questions in a quiz with new ones.
    // Only used when no student has taken the quiz, so no answers point to the old questions.
    public async Task<bool> ReplaceQuestionsAsync(int quizId, List<QuizQuestion> newQuestions)
    {
        try
        {
            var oldQuestions = await _db.QuizQuestions
                .Where(question => question.QuizId == quizId)
                .ToListAsync();

            _db.QuizQuestions.RemoveRange(oldQuestions);
            _db.QuizQuestions.AddRange(newQuestions);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[QuizRepository] ReplaceQuestions for quiz {@quizId} failed, error message: {@e}", quizId, e.Message);
            throw;
        }
    }
}