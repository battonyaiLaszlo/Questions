namespace Questions.Blazor.DTOs;

public class QuestionResponseDto
{
    public int Id { get; set; }
    public string Text { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MinAnswers { get; set; }
    public int MaxAnswers { get; set; }
}