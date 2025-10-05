using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Questions.DataAccess.Models;

public class Question
{
    public int Id { get; set; }
    [Required] [MaxLength(100)] public string Text { get; set; } = null!;
    [Required] public DateTime StartDate { get; set; }
    [Required] public DateTime EndDate { get; set; }
    [ForeignKey("User")] public string UserId { get; set; } = null!;
    public virtual User User { get; set; } = null!;
    [Required]public int MaxAnswers { get; set; }
    [Required]public int MinAnswers { get; set; }
    public virtual ICollection<Answer> Answers { get; set; } = null!;

}