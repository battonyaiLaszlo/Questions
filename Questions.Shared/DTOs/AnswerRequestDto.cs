using System.ComponentModel.DataAnnotations;

namespace Question.Shared.DTOs;

public class AnswerRequestDto
{
    public List<int> answerIds { get; set; } = null!;
    public int questionId { get; set; }
}