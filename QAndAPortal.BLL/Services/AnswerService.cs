using AutoMapper;
using QAndAPortal.BLL.Interfaces.AnswerService;
using Microsoft.EntityFrameworkCore;
using QAndAPortal.DAL;


public class AnswerService : IAnswerService
{

    private readonly IMapper mapper;
    private readonly AppDbContext dbContext;
    public AnswerService(IMapper mapper, AppDbContext dbContext)
    {
        this.mapper = mapper;
        this.dbContext = dbContext;
    }

    public async Task<List<AnswerDto>> GetAllAnswerService(int QuestionId)
    {
        var answer = await dbContext.Answers.Where(a => a.QuestionId == QuestionId).ToListAsync();
        var res = mapper.Map<List<AnswerDto>>(answer);
        return res;
    }
    public async Task<AnswerDto> AddAnswerService(CreateAnswerDto createAnswerDto)
    {
        var newAnswer = mapper.Map<Answer>(createAnswerDto);
        dbContext.Add(newAnswer);
        await dbContext.SaveChangesAsync();
        var res = mapper.Map<AnswerDto>(newAnswer);
        return res;
    }
    public async Task<bool> UpdateAnswerService(int Id, int userId, UpdateAnswerDto updateAnswerDto)
    {
        var Answer = await dbContext.Answers.FindAsync(Id);
        if (Answer == null) return false;
        if (Answer.UserId != userId) return false;
        var updated = mapper.Map(updateAnswerDto, Answer);
        await dbContext.SaveChangesAsync();
        var res = mapper.Map<AnswerDto>(updated);
        return true;
    }
    public async Task<bool> DeleteAnswerService(int Id, int userId)
    {
        var Answer = await dbContext.Answers.FindAsync(Id);
        if (Answer.UserId != userId)
        {
            return false;
        }
        if (Answer == null)
            return false;
        dbContext.Answers.Remove(Answer);
        await dbContext.SaveChangesAsync();
        return true;
    }


}