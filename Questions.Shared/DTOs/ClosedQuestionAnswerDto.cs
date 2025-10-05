namespace Question.Shared.DTOs;

public class ClosedQuestionAnswerDto
{
    public string Text { get; set; } = null!;
    public int Count { get; set; }
    public float Ratio { get; set; }
}