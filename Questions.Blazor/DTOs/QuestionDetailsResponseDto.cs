namespace Questions.Blazor.DTOs;

public class QuestionDetailsResponseDto
{
    public QuestionResponseDto Question { get; set; } = null!;
    public List<AnswerResponseDto> Answers { get; set; } = null!;
    public List<string> Emails { get; set; } = null!;
}