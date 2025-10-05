using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Questions.DataAccess.Models;

namespace Questions.DataAccess;

public class QuestionsDbContext: IdentityDbContext<User, UserRole, string>
{
    public DbSet<Question> Questions { get; set; } = null!;
    public DbSet<Answer> Answers { get; set; } = null!;
    public DbSet<AnsweredByUser> AnsweredByUsers { get; set; } = null!;
    
    public QuestionsDbContext(DbContextOptions<QuestionsDbContext> options) :base(options) {}
}