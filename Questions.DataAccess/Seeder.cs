using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Questions.DataAccess.Models;
using Questions.DataAccess.Services;

namespace Questions.DataAccess;

public static class Seeder
{
    public async static Task Seed(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<QuestionsDbContext>();
        var usersService = serviceProvider.GetRequiredService<IUsersService>();
        var questionsService = serviceProvider.GetRequiredService<IQuestionsService>();
        var answersService = serviceProvider.GetRequiredService<IAnswersService>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<UserRole>>();

        
        if (context.Users.Any()) return;
        // CREATE ROLES
        await roleManager.CreateAsync(new UserRole(Role.Felhasznalo.ToString()));
        await roleManager.CreateAsync(new UserRole(Role.Rendszeradmin.ToString()));
        // CREATING USERS
        for (int i = 1; i <= 10; i++)
        {
            var user = new User
            {
                Name = $"test{i}@test.com",
                UserName = $"test{i}@test.com",
                Email = $"test{i}@test.com",
            };
            await usersService.AddUserAsync(user, "Test123.");
        }

        User admin = new User
        {
            Name = $"admin@admin.com",
            UserName = $"Admin",
            Email = "admin@admin.com",
        };
        await usersService.AddUserAsync(admin, "Admin123.");
        
        // CREATING QUESTIONS
        var usersList = context.Users.ToList();
        for (int i = 1; i <= 10; i++)
        {
            var question = new Question
            {
                Id = i,
                Text = $"{i}. My question is...?",
                MinAnswers = 2,
                MaxAnswers = 3,
                StartDate = DateTime.Now.AddDays(-1),
                EndDate = DateTime.Now.AddDays(i * 2),
                UserId = usersList[new Random().Next(0, usersList.Count)].Id
            };

            await questionsService.CreateQuestionAsync(question);
        }
        
        // CREATING ANSWERS 
        var questionsList = context.Questions.ToList();

        for (int i = 1; i <= 40; i++)
        {
            var answer = new Answer
            {
                Id = i,
                Count = 0,
                QuestionId = (int)Math.Ceiling(i / 4.0),
                Text = $"{i}. My answer is...!",
            };
            await answersService.CreateAnswerAsync(answer);
        }
    }
}