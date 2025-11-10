

namespace QAndAPortal.BLL.Interfaces.QuestionService;

public interface IQuestionService
{
    public List<QuestionDto> GetAllQuestionService();
    public Task<QuestionDto> GetQuestionByIdService(int Id);
    public Task<QuestionDto> AddQuestionService(CreateQuestionDto createQuestionDto);
    public Task<bool> UpdateQuestionService(int Id, int userId, UpdateQuestionDto updateQuestionDto);
    public Task<bool> DeleteQuestionService(int Id, int userId);
    public Task<QuestionDto> EndQuestionThreadService(int QuestionId);
}