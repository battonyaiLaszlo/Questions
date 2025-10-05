using Microsoft.EntityFrameworkCore;
using Questions.DataAccess.Models;

namespace Questions.DataAccess.Services;

public class AnswersService : IAnswersService
{
    private readonly QuestionsDbContext _context;

    public AnswersService(QuestionsDbContext context)
    {
        _context = context;
    }
    
    public async Task CreateAnswerAsync(Answer answer)
    {
        await _context.Answers.AddAsync(answer);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Answer>?> GetAnswersByQuestionIdAsync(int questionId)
    {
        var questions = await _context.Answers
            .Where(a => a.QuestionId == questionId)
            .ToListAsync();

        return questions;
    }

    public async Task<int> GetAnswerCountAsync(int answerId)
    {
        var answer = await _context.Answers
            .Where(a => a.Id == answerId)
            .FirstOrDefaultAsync();
        if (answer == null) throw new InvalidDataException();

        return answer.Count;
    }

    public async Task AddToAnswerCountAsync(int answerId)
    {
        var answer = await _context.Answers.FirstOrDefaultAsync(a => a.Id == answerId);
        if (answer == null) throw new InvalidDataException();
        
        answer.Count++;
        await _context.SaveChangesAsync();
    }
}