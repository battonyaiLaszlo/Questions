using Microsoft.EntityFrameworkCore;
using Questions.DataAccess.Models;

namespace Questions.DataAccess.Services;

public class QuestionsService : IQuestionsService
{
    private readonly QuestionsDbContext _context;
    
    public QuestionsService(QuestionsDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<Question>> GetAllQuestionsAsync()
    {
        return await _context.Questions.ToListAsync();
    }

    public async Task<List<Question>> GetActiveQuestionsAsync()
    {
        var questions = await _context.Questions
            .Where(q => q.StartDate <= DateTime.Now && q.EndDate >= DateTime.Now)
            .OrderBy(q => q.EndDate)
            .ToListAsync();
        
        return questions;
    }

    public async Task<List<Question>> GetClosedQuestionsAsync()
    {
        var questions = await _context.Questions
            .Where(q => q.EndDate < DateTime.Now)
            .OrderBy(q => q.EndDate)
            .ToListAsync();
        
        return questions;
    }

    public async Task<Question?> GetQuestionsByIdAsync(int id)
    {
        var question = await _context.Questions
            .Where(q => q.Id == id)
            .FirstOrDefaultAsync();
        
        return question;
    }

    public async Task CreateQuestionAsync(Question question)
    {
        await _context.Questions.AddAsync(question);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Question>> GetUsersQuestionsAsync(string userId)
    {
        var user = _context.Users.Where(u => u.Id == userId);
        if (user == null) throw new KeyNotFoundException();

        var questions = await _context.Questions
            .Where(q => q.UserId == userId)
            .ToListAsync();
        
        return questions;
    }

    public async Task<bool> IsQuestionClosedAsync(int questionId)
    {
        var questions = await GetClosedQuestionsAsync();
        return questions.Any(q => q.Id == questionId);
    }

    public async Task<List<string>> GetUsersOfQuestionAsync(int questionId)
    {
        var userIds = await _context.AnsweredByUsers.Where(a => a.QuestionId == questionId).Select(a => a.UserId).ToListAsync();
        List<string> emails = new List<string>();

        foreach (string userId in userIds)
        {
            var email = await _context.Users.Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefaultAsync();
            emails.Add(email!);
        }
        
        return emails;
    }
}