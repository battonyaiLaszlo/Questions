using Questions.DataAccess.Models;

namespace Questions.DataAccess.Services;

public interface IQuestionsService
{
    public Task<List<Question>> GetAllQuestionsAsync();
    public Task<List<Question>> GetActiveQuestionsAsync();
    public Task<List<Question>> GetClosedQuestionsAsync();
    public Task<Question?> GetQuestionsByIdAsync(int id);
    public Task CreateQuestionAsync(Question question);
    public Task<List<Question>> GetUsersQuestionsAsync(string userId);
    public Task<bool> IsQuestionClosedAsync(int questionId);
    public Task<List<string>> GetUsersOfQuestionAsync(int questionId);
}