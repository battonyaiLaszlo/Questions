using Questions.DataAccess.Models;

namespace Questions.DataAccess.Services;

public interface IAnswersService
{
    public Task CreateAnswerAsync(Answer answer);
    public Task<List<Answer>?> GetAnswersByQuestionIdAsync(int questionId);
    public Task<int> GetAnswerCountAsync(int answerId);
    public Task AddToAnswerCountAsync(int answerId);
    
}