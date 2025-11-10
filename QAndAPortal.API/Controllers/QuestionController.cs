using QAndAPortal.BLL.Interfaces.QuestionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class QuestionController : ControllerBase
{
    private readonly IQuestionService questionService;
    public QuestionController( IQuestionService questionService)
    {
        this.questionService = questionService;
    }

    [HttpGet]
    public ActionResult<List<QuestionDto>> GetAllQuestion()
    {
        var res = questionService.GetAllQuestionService();
        return Ok(res);
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<List<QuestionDto>>> GetQuestionById(int Id)
    {
        var question = await questionService.GetQuestionByIdService(Id);
        return Ok(question);
    }


    [HttpPost]
    [Authorize(Policy = "ApprovedOnly")]
    public async Task<ActionResult<QuestionDto>> AddQuestion([FromBody] CreateQuestionDto createQuestionDto)
    {
        var res = await questionService.AddQuestionService(createQuestionDto);
        return Ok(res);
    }

    [HttpPatch]
    [Authorize(Policy = "ApprovedOnly")]
    public async Task<ActionResult> UpdateQuestion(int Id, UpdateQuestionDto updateQuestionDto)
    {
        int userId = int.Parse(User.FindFirst("UserId").Value);
        var res = await questionService.UpdateQuestionService(Id,userId, updateQuestionDto);
        if(res) return Forbid();
        return Ok();
    }

    [HttpDelete("{Id}")]
    [Authorize(Policy = "ApprovedOnly")]
    public async Task<ActionResult> DeleteQuestion(int Id)
    {
        int userId = int.Parse(User.FindFirst("UserId").Value);
        var res = await questionService.DeleteQuestionService(Id,userId);
        if (res) return Ok();
        return Forbid();
    }

    [HttpPatch("endQuestionThread/{QuestionId}")]
    [Authorize(Roles = "Admin")]
    public async Task<QuestionDto> EndQuestionThread(int QuestionId)
    {
        var res = await questionService.EndQuestionThreadService(QuestionId);
        return res;
    }


}