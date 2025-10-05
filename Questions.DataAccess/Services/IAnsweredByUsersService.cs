using Questions.DataAccess.Models;

namespace Questions.DataAccess.Services;

public interface IAnsweredByUsersService
{
    public Task MarkQuestionAsAnsweredByUserAsync(AnsweredByUser answeredByUser);
    public Task<List<int>> GetUsersAnsweredQuestionsByIdAsync(string userId);
    public Task<bool> IsAnsweredByUserAsync(AnsweredByUser answeredByUser);
}