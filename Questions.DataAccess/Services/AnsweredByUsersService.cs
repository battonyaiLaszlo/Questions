using Microsoft.EntityFrameworkCore;
using Questions.DataAccess.Models;

namespace Questions.DataAccess.Services;

public class AnsweredByUsersService : IAnsweredByUsersService
{
    private readonly QuestionsDbContext _context;

    public AnsweredByUsersService(QuestionsDbContext context)
    {
        _context = context;
    }
    
    public async Task MarkQuestionAsAnsweredByUserAsync(AnsweredByUser answeredByUser)
    {
        await _context.AnsweredByUsers.AddAsync(answeredByUser);
        await _context.SaveChangesAsync();
    }

    public async Task<List<int>> GetUsersAnsweredQuestionsByIdAsync(string userId)
    {
        var ids = await _context.AnsweredByUsers
            .Where(a => a.UserId == userId)
            .Select(a => a.QuestionId)
            .ToListAsync();
        
        return ids;
    }

    public async Task<bool> IsAnsweredByUserAsync(AnsweredByUser answeredByUser)
    {
        var answer = await _context.AnsweredByUsers.FirstOrDefaultAsync(a => a.UserId == answeredByUser.UserId && a.QuestionId == answeredByUser.QuestionId);
        if (answer is null) return false;
        return true;
    }
}