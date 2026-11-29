namespace api.DTO
{
    public class DashboardResponseDto
    {
        //Holds the list of courses passed to the dashboard view.
        public List<DashboardCourseDto> Courses { get; set; } = new();
    }

    public class DashboardCourseDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public List<DashboardQuizDto> Quizzes { get; set; } = new();
    }

    public class DashboardQuizDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int QuestionCount { get; set; }
        public double BestPercentage { get; set; } 
        public int AttemptCount { get; set; }
    }

}