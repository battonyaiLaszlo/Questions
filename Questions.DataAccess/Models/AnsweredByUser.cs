using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Questions.DataAccess.Models;

public class AnsweredByUser
{
    [Key]
    public int Id { get; set; }
    [ForeignKey("User")]
    public string UserId { get; set; } = null!;
    public virtual User User { get; set; } = null!;
    [ForeignKey("Question")]
    public int QuestionId { get; set; }
    public virtual Question Question { get; set; } = null!;
}