namespace QAndAPortal.BLL.Interfaces.AnswerService;

public interface IAnswerService
{
    public Task<List<AnswerDto>> GetAllAnswerService(int QuestionId);
    public Task<AnswerDto> AddAnswerService(CreateAnswerDto createAnswerDto);
    public Task<bool> UpdateAnswerService(int Id, int userId, UpdateAnswerDto updateAnswerDto);
    
    public Task<bool> DeleteAnswerService(int Id, int userId);

}