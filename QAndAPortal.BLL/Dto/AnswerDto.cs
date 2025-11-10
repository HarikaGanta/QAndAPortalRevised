public class CreateAnswerDto
{
    public int QuestionId { get; set; }
    public int UserId { get; set; }
    public string Ans { get; set; }
}

public class UpdateAnswerDto
{
    public string Ans { get; set; }
}
public class AnswerDto
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public int UserId { get; set; }
    public string Ans { get; set; }
}