using System.ComponentModel.DataAnnotations;
using QAndAPortal.DAL.Enums.Status;
using QAndAPortal.DAL.Enums.UserRole;

namespace QAndAPortal.DAL.Entities.User;
public class User
{
    public int UserId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public UserRole Role { get; set; }
    public Status Privilege { get; set; }
    public Status AdminStatus{ get; set; }

    //Navigation property
    //one user many questions
    public ICollection<Question> Question { get; set; } = new List<Question>();
    //many answers
    public ICollection<Answer> Answer { get; set; } = new List<Answer>();
}