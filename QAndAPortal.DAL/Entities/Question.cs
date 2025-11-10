using QAndAPortal.DAL.Entities.User;

public class Question
{
    //Primary key
    public int Id { get; set; }
    //Foreign key from UserModel
    public int UserId { get; set; }
    public string Que { get; set; }
    public bool EndQue { get; set; } = false;

    //Navigation property
    //every question has one user
    public User? User { get; set; }
    //every question has many ans
    public ICollection<Answer> Answer { get; set; } = new List<Answer>();
}