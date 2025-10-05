using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Questions.DataAccess.Models;

public class Answer
{
    [Key]
    public int Id { get; set; }
    [ForeignKey("Question")]
    public int QuestionId { get; set; }

    public virtual Question Question { get; set; } = null!;
    [MaxLength(100)]
    public string Text { get; set; } = string.Empty;
    public int Count { get; set; }
}