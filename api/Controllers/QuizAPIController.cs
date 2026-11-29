using api.Models;
using api.DAL;
using api.Services;
using api.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace api.Controllers;


[ApiController]
[Route("api/quizzes")]
public class QuizAPIController : ControllerBase
{
    private readonly IQuizRepository _quizRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IQuizService _quizService;
    private readonly ILogger<QuizAPIController> _logger;

    public QuizAPIController(IQuizRepository quizRepository, ICourseRepository courseRepository, IQuizService quizService, ILogger<QuizAPIController> logger)
    {
        _quizRepository = quizRepository;
        _courseRepository = courseRepository;
        _quizService = quizService;
        _logger = logger;
    }

    // GET: all quizzes (list)
    [HttpGet]
    public async Task<IActionResult> QuizList()
    {
        var quizzes = await _quizRepository.GetAllQuizzes();
        if (quizzes == null)
        {
            _logger.LogError("[QuizAPIController] Quiz list not found while executing _quizRepository.GetAllQuizzes()");
            return NotFound("Quiz list not found");
        }

        var quizDtos = quizzes.Select(quiz => new QuizDto
        {
            Id = quiz.Id,
            Title = quiz.Title,
            Description = quiz.Description,
            CourseId = quiz.CourseId,
            CourseName = quiz.Course.Name,
            QuestionCount = quiz.Questions.Count
        });
        return Ok(quizDtos);
    }

    // CREATE QUIZ
    [Authorize(Roles = "TEACHER")] // Sørger for at det kun er lærere som kan nå denne siden, til og med når den er direkte skrevet inn i URL.
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateQuizDto createQuizDto)
    {
        // Get studentId (for creation) from login token - convert to int
        if (!int.TryParse(User.FindFirst("studentId")?.Value, out var studentId))
            return Unauthorized();

        var course = await _courseRepository.GetCourseById(createQuizDto.CourseId);
        if (course == null)
        {
            return BadRequest("Choose an existing course");
        }
        var newQuiz = new Quiz
        {
            Title = createQuizDto.Title,
            Description = createQuizDto.Description,
            CourseId = createQuizDto.CourseId,
            CreatedByStudentId = studentId,

            //Convert each Create-Quiz-Question-Dto to Quiz-Question
            Questions = createQuizDto.Questions.Select((q, i) => new QuizQuestion
            {
                Prompt = q.Prompt.Trim(),
                CorrectAnswer = q.CorrectAnswer.Trim(),
                Points = q.Points,
                Order = i + 1
            }).ToList()
        };

        bool returnOk = await _quizRepository.Create(newQuiz);
        if (!returnOk)
        {
            _logger.LogWarning("[QuizAPIController] Quiz creation failed {@quiz}", newQuiz);
            return StatusCode(500, "Internal server error");
        }

        var quizDto = new QuizDto
        {
            Id = newQuiz.Id,
            Title = newQuiz.Title,
            Description = newQuiz.Description,
            CourseId = newQuiz.CourseId,
            CourseName = course.Name,
            QuestionCount = newQuiz.Questions.Count
        };
        return Created($"/api/quizzes/{newQuiz.Id}", quizDto);
    }

    // DELETE: /api/quizzes/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = "TEACHER")]
    public async Task<IActionResult> Delete(int id)
    {
        bool returnOk = await _quizRepository.Delete(id);
        if (returnOk)
        {
            _logger.LogInformation("[QuizAPIController] Quiz {Id} was deleted", id);
            return NoContent();   // 204: deleted, nothing to send back
        }

        _logger.LogWarning("[QuizAPIController] Quiz deletion failed, quiz {Id} not found", id);
        return NotFound("Quiz not found");
    }

        // UPDATE - Put: /api/quizzes/{id}
    // Domain rule: title, description and course can always change, but the questions can only change while no student has taken the quiz
    [HttpPut("{id}")]
    [Authorize(Roles = "TEACHER")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateQuizDto quizDto)
    {
        var quiz = await _quizRepository.GetQuizById(id);
        if (quiz == null)
        {
            _logger.LogWarning("[QuizAPIController] Update failed, quiz {Id} not found", id);
            return NotFound("Quiz not found");
        }

        var course = await _courseRepository.GetCourseById(quizDto.CourseId);
        if (course == null)
        {
            return BadRequest("Choose an existing course");
        }

        //1. Title, description and course can always be updated
        quiz.Title = quizDto.Title;
        quiz.Description = quizDto.Description;
        quiz.CourseId = quizDto.CourseId;

        bool returnOk = await _quizRepository.Update(quiz);
        if (!returnOk)
        {
            _logger.LogWarning("[QuizAPIController] Quiz update failed for quiz {Id}", id);
            return StatusCode(500, "Internal server error");
        }

        //2. The questions are locked once a student has taken the quiz
        bool hasAttempts = await _quizRepository.HasAttemptsAsync(id);
        if (hasAttempts)
        {
            _logger.LogInformation("[QuizAPIController] Quiz {Id} has attempts, so only title, description and course were updated", id);
            return NoContent();
        }

        //3. No attempts yet: replace the questions with the ones from the form
        var newQuestions = quizDto.Questions.Select((q, i) => new QuizQuestion
        {
            QuizId = id,
            Prompt = q.Prompt.Trim(),
            CorrectAnswer = q.CorrectAnswer.Trim(),
            Points = q.Points,
            Order = i + 1
        }).ToList();

        bool questionsOk = await _quizRepository.ReplaceQuestionsAsync(id, newQuestions);
        if (!questionsOk)
        {
            _logger.LogWarning("[QuizAPIController] Replacing questions failed for quiz {Id}", id);
            return StatusCode(500, "Internal server error");
        }

        _logger.LogInformation("[QuizAPIController] Quiz {Id} and its questions were updated", id);
        return NoContent(); // 204: success, nothing to send back
    }

    // GET: /api/quizzes/{id}/edit - quiz WITH correct answers, for the TEACHER's edit form
    [HttpGet("{id}/edit")]
    [Authorize(Roles = "TEACHER")] // this endpoint reveals the answers
    public async Task<IActionResult> GetForEdit(int id)
    {
        var quiz = await _quizRepository.GetQuizForTakingAsync(id);
        if (quiz == null)
        {
            _logger.LogWarning("[QuizAPIController] Edit requested for quiz {Id}, but it was not found", id);
            return NotFound("Quiz not found");
        }

                var editQuizDto = new EditQuizDto
        {
            Title = quiz.Title,
            Description = quiz.Description,
            CourseId = quiz.CourseId,
            Questions = quiz.Questions.Select(q => new CreateQuizQuestionDto
            {
                Prompt = q.Prompt,
                CorrectAnswer = q.CorrectAnswer,
                Points = q.Points
            }).ToList(),
            HasAttempts = await _quizRepository.HasAttemptsAsync(id) // the frontend locks the questions if true
        };
        return Ok(editQuizDto);
    }

    // GET: /api/quizzes/{id}/take - quiz for a STUDENT, WITHOUT correct answers
    [HttpGet("{id}/take")]
    public async Task<IActionResult> Take(int id)
    {
        var quiz = await _quizRepository.GetQuizForTakingAsync(id);
        if (quiz == null)
        {
            _logger.LogWarning("[QuizAPIController] Quiz id {Id} not found", id);
            return NotFound("Quiz not found");
        }

        var takeQuizDto = new TakeQuizDto
        {
            Id = quiz.Id,
            Title = quiz.Title,
            Description = quiz.Description,
            CourseCode = quiz.Course.Code,
            Questions = quiz.Questions.Select(q => new TakeQuizQuestionDto
            {
                Id = q.Id,
                Prompt = q.Prompt,
                Points = q.Points,
                Order = q.Order
            }).ToList()
        };
        return Ok(takeQuizDto);
    }

    // POST /api/quizzes/{id}/attempts - submit a STUDENT's answers, grades them on the server and saves attempt
    [HttpPost("{id}/attempts")]
    public async Task<IActionResult> SubmitAttempt(int id, [FromBody] SubmitQuizAttemptDto submission)
    {
        if (!int.TryParse(User.FindFirst("studentId")?.Value, out var studentId))
            return Unauthorized();

        var quiz = await _quizRepository.GetQuizById(id);
        if (quiz == null)
        {
            _logger.LogWarning("[QuizAPIController] Submit failed, quiz{Id} not found", id);
            return NotFound("Quiz not found");
        }

        var result = await _quizService.GradeQuizAsync(id, submission, studentId);
        if (result == null)
        {
            _logger.LogWarning("[QuizAPIController] Invalid submission for quiz {Id}", id);
            return BadRequest("The answers do not match the questions in this quiz");
        }

        return Ok(result);
    }

    // GET /api/quizzes/{id}/results/latest
    [HttpGet("{id}/results/latest")]
    public async Task<IActionResult> GetLatestResult(int id)
    {
        if (!int.TryParse(User.FindFirst("studentId")?.Value, out var studentId))
            return Unauthorized();

        var latestResult = await _quizService.GetLatestResultAsync(id, studentId);
        if (latestResult == null)
        {
            _logger.LogWarning("[QuizAPIController] Could not find latest result for quiz {Id}", id);
            return NotFound("You have not taken this quiz yet");
        }

        return Ok(latestResult);
    }


}

