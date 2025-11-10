using AutoMapper;
using QAndAPortal.BLL.Interfaces.QuestionService;
using QAndAPortal.DAL;


public class QuestionService : IQuestionService
{

    private readonly IMapper mapper;
    private readonly AppDbContext dbContext;
    public QuestionService(IMapper mapper, AppDbContext dbContext)
    {
        this.mapper = mapper;
        this.dbContext = dbContext;
    }
    

    public List<QuestionDto> GetAllQuestionService()
    {
        var questions = dbContext.Question;
        var res = mapper.Map<List<QuestionDto>>(questions);
        return res;
    }
    public async Task<QuestionDto> GetQuestionByIdService(int Id)
    {
        var question = await dbContext.Question.FindAsync(Id);
        var res = mapper.Map<QuestionDto>(question);
        return res;
    }
    public async Task<QuestionDto> AddQuestionService(CreateQuestionDto createQuestionDto)
    {
        var newQuestion = mapper.Map<Question>(createQuestionDto);
        newQuestion.EndQue = false;
        dbContext.Add(newQuestion);
        await dbContext.SaveChangesAsync();
        var res = mapper.Map<QuestionDto>(newQuestion);
        return res;
    }
    public async Task<bool> DeleteQuestionService(int Id,int userId)
    {
        var question = await dbContext.Question.FindAsync(Id);
        if (question == null || question.UserId!=userId)
            return false;

        dbContext.Question.Remove(question);
        await dbContext.SaveChangesAsync();
        return true;
    }
    public async Task<bool> UpdateQuestionService(int Id,int userId, UpdateQuestionDto updateQuestionDto)
    {
        var question = await dbContext.Question.FindAsync(Id);
        if (question == null) return false;
        if (question.UserId != userId) return false;
        var updated = mapper.Map(updateQuestionDto, question);
        await dbContext.SaveChangesAsync();
        var res = mapper.Map<QuestionDto>(updated);
        return true;
    }
    public async Task<QuestionDto> EndQuestionThreadService(int QuestionId)
    {
        var question = await dbContext.Question.FindAsync(QuestionId);
        if (question == null) return null;

        question.EndQue = true;

        await dbContext.SaveChangesAsync();

        var res = mapper.Map<QuestionDto>(question);
        return res;
    }

}