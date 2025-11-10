public class CreateQuestionDto
{
    public int UserId { get; set; }
    public string Que { get; set; }
}

public class UpdateQuestionDto
{
    public string Que { get; set; }
    public bool EndQue{ get; set; }= false;
}

public class QuestionDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Que { get; set; }
    public bool EndQue{ get; set; }= false;
    // public ICollection<AnswerDto> Answer { get; set; } = new List<AnswerDto>();
}