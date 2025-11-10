
using QAndAPortal.DAL.Enums.Status;
using QAndAPortal.DAL.Enums.UserRole;

public class CreateUserDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    // public UserRole Role { get; set; }
    

}
public class UpdateUserDto
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }

}

public class UserDto
{
    public int UserId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public UserRole Role { get; set; }
    public Status Privilege { get; set; }
    public Status AdminStatus{ get; set; }
    // public ICollection<QuestionDto> Question { get; set; } = new List<QuestionDto>();
    // public ICollection<AnswerDto> Answer { get; set; } = new List<AnswerDto>();

}