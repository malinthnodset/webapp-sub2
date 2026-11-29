namespace api.DTO
{
    // What the teacher's edit form gets: the quiz WITH answers, plus whether students have taken it
    // Questions can only be edited while HasAttempts is false
    public class EditQuizDto : CreateQuizDto
    {
        public bool HasAttempts { get; set; }
    }
}