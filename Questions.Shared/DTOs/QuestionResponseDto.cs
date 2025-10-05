namespace Question.Shared.DTOs;

public class QuestionResponseDto
{
    public int Id { get; init; }
    public string Text { get; init; } = null!;
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public int MinAnswers { get; init; }
    public int MaxAnswers { get; init; }
}