namespace Question.Shared.DTOs;

public class CreateNewQuestionDto
{
    public string UserId { get; set; } = null!;
    public string Question { get; set; } = null!;
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public List<string> Answers { get; set; } = null!;
    public int MinAnswers { get; set; }
    public int MaxAnswers { get; set; }
    
}