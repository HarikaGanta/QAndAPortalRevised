using QAndAPortal.BLL.Interfaces.AnswerService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class AnswerController : ControllerBase
{
    private readonly IAnswerService answerService;
    public AnswerController(IAnswerService answerService)
    {
        this.answerService = answerService;
    }


    [HttpGet("{QuestionId}")]
    [Authorize]
    public async Task<ActionResult<List<AnswerDto>>> GetAnswerByQuestionId(int QuestionId)
    {
        var res = await answerService.GetAllAnswerService(QuestionId);
        return Ok(res);
    }

    [HttpPost]
    [Authorize(Policy = "ApprovedOnly")]
    public async Task<ActionResult<AnswerDto>> AddAnswer(CreateAnswerDto createAnswerDto)
    {
        var res = await answerService.AddAnswerService(createAnswerDto);
        return Ok(res);
    }

    [HttpPatch]
    [Authorize(Policy = "ApprovedOnly")]
    public async Task<ActionResult<AnswerDto>> UpdateAnswer(int Id, UpdateAnswerDto updateAnswerDto)
    {
        var userId = int.Parse(User.FindFirst("UserId").Value);
        var res = await answerService.UpdateAnswerService(Id, userId,updateAnswerDto);
        if (!res) return Forbid();
        return Ok();
    }

    [HttpDelete("{Id}")]
    [Authorize(Policy = "ApprovedOnly")]
    public async Task<ActionResult> DeleteQuestion(int Id)
    {
        //from jwt
        var userId = int.Parse(User.FindFirst("UserId").Value);
        var res = await answerService.DeleteAnswerService(Id, userId);
        if (!res) return Forbid();
        return Ok();
    }

}