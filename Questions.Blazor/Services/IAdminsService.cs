using Questions.Blazor.DTOs;
using Questions.Blazor.ViewModels;

namespace Questions.Blazor.Services;

public interface IAdminsService
{
    public Task<List<QuestionResponseDto?>?> GetMyQuestions(string userId);
    public Task<QuestionDetailsResponseDto?> GetQuestionDetails(int questionId, string userId);
    public Task<(int status, string message)> CreateNewQuestion(NewQuestionViewModel newQuestion);
}