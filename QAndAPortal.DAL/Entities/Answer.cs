using System.ComponentModel.DataAnnotations;
using QAndAPortal.DAL.Entities.User;

public class Answer
{
    //Primary key
    public int Id{ get; set; }
    public int QuestionId{ get; set; }
    //Foreign key from UserModel
    public int UserId{ get; set; }
    public string Ans{ get; set; }

    //Navigation property
    //every ans corresponds to only one question
    public Question Question { get; set; }
    //every ans corresponds to one user
    public User User { get; set; }
}