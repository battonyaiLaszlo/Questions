using System.Net.Http.Json;
using Questions.Blazor.DTOs;
using Questions.Blazor.ViewModels;

namespace Questions.Blazor.Services;

public class AdminsService : IAdminsService
{
    private readonly HttpClient _httpClient;

    public AdminsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    public async Task<List<QuestionResponseDto?>?> GetMyQuestions(string userId)
    {
        
        var response = await _httpClient.GetAsync($"/api/visitor/questions/{userId}/usersQuestions");

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<List<QuestionResponseDto?>>();
        }
        else
        {
            Console.WriteLine(response);
        }
        
        return null;
    }

    public async Task<QuestionDetailsResponseDto?> GetQuestionDetails(int questionId, string userId)
    {
        var response = await _httpClient.GetAsync($"/api/Visitor/questions/{questionId}/adminDetails/{userId}");
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<QuestionDetailsResponseDto>();
        return null;
    }

    public async Task<(int status, string message)> CreateNewQuestion(NewQuestionViewModel newQuestion)
    {
        var response = await _httpClient.PostAsJsonAsync($"/api/Visitor/createNewQuestion", newQuestion);
        var responseDto = await response.Content.ReadFromJsonAsync<NewQuestionResponseDto>();
        return ((int)response.StatusCode, responseDto?.message ?? "");
    }
}