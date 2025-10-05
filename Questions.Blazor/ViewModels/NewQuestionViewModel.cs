using System.ComponentModel.DataAnnotations;

namespace Questions.Blazor.ViewModels;

public class NewQuestionViewModel
{
    public string UserId { get; set; } = String.Empty;
    [Required(ErrorMessage = "Kérdés megadása kötelező!")] public string Question { get; set; } = null!;
    [Required(ErrorMessage = "Kezdő időpont megadása kötelező!")] public DateTime? StartsAt { get; set; }
    [Required(ErrorMessage = "Záró időpont megadása kötelező!")] public DateTime? EndsAt { get; set; }
    public List<string> Answers { get; set; } = null!;
    [Required][Range(1, 100, ErrorMessage = "A minimális válaszok száma 1 és 100 között kell legyen.")]
    public int MinAnswers { get; set; }
    [Required][Range(1, 100, ErrorMessage = "A minimális válaszok száma 1 és 100 között kell legyen.")]
    public int MaxAnswers { get; set; }
}