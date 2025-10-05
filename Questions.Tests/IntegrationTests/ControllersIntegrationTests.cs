using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Question.Shared.DTOs;
using Questions.DataAccess;
using Questions.DataAccess.Models;
using Xunit;
using Questions.WebAPI;
using Xunit.Abstractions;

namespace Questions.Tests.IntegrationTests;

public class ControllersIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly ITestOutputHelper _output;
    
    private static readonly LoginRequestDto UserLogin1 = new()
    {
        Email = "user1@example.com",
        Password = "User.123"
    };
    private static readonly LoginRequestDto UserLogin2 = new()
    {
        Email = "user2@example.com",
        Password = "User.123"
    };
    private static readonly LoginRequestDto UserLogin3 = new()
    {
        Email = "user3@example.com",
        Password = "User.123"
    };

    public ControllersIntegrationTests(ITestOutputHelper output)
    {
        _output = output;
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "IntegrationTest");
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace the real database with an in-memory database
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<QuestionsDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                services.AddDbContext<QuestionsDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestQuestionsDatabase");
                });

                //Seed the database with initial data
                using var scope = services.BuildServiceProvider().CreateScope();
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<QuestionsDbContext>();
                db.Database.EnsureCreated();

                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<UserRole>>();
                SeedRoles(roleManager);
                
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
                SeedUsers(userManager);
                
                SeedQuestionsAndAnswers(db).Wait();
                //SeedAnsweredByUsers(db);
            });
        });

        _client = _factory.CreateClient();
    }

    #region /api/user/register

    [Fact]
    public async Task RegisterUser_WithUnusedEmail()
    {
        // Arrange
        var newUser = new RegisterRequestDto
        {
            Email = "test@test123121.com",
            Password = "Password123!",
            Name = "test@test123121.com"
        };
        
        // Act
        var response = await _client.PostAsJsonAsync("/api/user/register", newUser);
        _output.WriteLine( await response.Content.ReadAsStringAsync());
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task RegisterUser_WithAlreadyUsedEmail()
    {
        // Arrange
        var newUser = new RegisterRequestDto
        {
            Email = "test@test123121.com",
            Password = "Password123!",
            Name = "test@test123121.com"
        };
        
        var newUser2 = new RegisterRequestDto
        {
            Email = "test@test123121.com",
            Password = "Password123!",
            Name = "name"
        };
        
        // Act
        await _client.PostAsJsonAsync("/api/user/register", newUser);
        var response = await _client.PostAsJsonAsync("/api/user/register", newUser2);
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.NotNull(content);
    }
    
    #endregion
    
    #region /api/user/login

    [Fact]
    public async Task Login_WithCorrectCredentials()
    {
        // Arrange
        var user = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
        };
        // Act
        var response = await _client.PostAsJsonAsync("/api/user/login", user);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithIncorrectCredentials()
    {
        // Arrange
        var user = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = "WrongPassword!",
        };
        // Act
        var response = await _client.PostAsJsonAsync("/api/user/login", user);
        var content = await response.Content.ReadAsStringAsync();
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(content);
    }
    
    #endregion
    
    #region /api/user/logout

    [Fact]
    public async Task Logout_AfterLogin()
    {
        // Arrange
        var user = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
        };
        // Act
        await _client.PostAsJsonAsync("/api/user/login", user);
        var response = await _client.PostAsJsonAsync("/api/user/logout", new {});
        //Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
    
    [Fact]
    public async Task Logout_WithoutLogin()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/user/logout", new {});
        //Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    #endregion
    
    #region /api/user/logout-b

    [Fact]
    public async Task Logout_DbSetToLogout()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
            FromAdminPortal = true,
        };
        
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userLogin.Email);
        Assert.True(user!.IsLoggedIn);
        var response = await _client.PostAsJsonAsync("/api/user/logout-b", user.Id);
        //Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        _context.Entry(user!).Reload();
        Assert.False(user!.IsLoggedIn);
    }
    
    #endregion
    
    #region /api/Visitor/active

    [Fact]
    public async Task GetActiveQuestions_Authorized()
    {
        // Arrange
        var user = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
        };
        
        // Act
        await _client.PostAsJsonAsync("/api/user/login", user);
        var response = await _client.GetAsync("/api/Visitor/active");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }

    [Fact]
    public async Task GetActiveQuestions_Unauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/Visitor/active");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    #endregion

    #region /api/Visitor/closed
    
    [Fact]
    public async Task GetClosedQuestions_Authorized()
    {
        // Arrange
        var user = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
        };
        
        // Act
        await _client.PostAsJsonAsync("/api/user/login", user);
        var response = await _client.GetAsync("/api/Visitor/closed");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }

    [Fact]
    public async Task GetClosedQuestions_Unauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/Visitor/closed");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    #endregion

    #region /api/Visitor/questions/{questionId}/details

    [Fact]
    public async Task GetQuestionDetails_Authorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin2.Email,
            Password = UserLogin2.Password
        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == userLogin.Email))!.Id;
        var questionId = (await _context.Questions.FirstOrDefaultAsync(q => q.UserId == userId))!.Id;
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.GetAsync($"/api/Visitor/questions/{questionId}/details");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }

    [Fact]
    public async Task GetQuestionDetails_Unauthorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();

        var questionId = (await _context.Questions.FirstOrDefaultAsync())!.Id;
        // Act
        var response = await _client.GetAsync($"/api/Visitor/questions/{questionId}/details");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task GetQuestionDetails_ClosedQuestion()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password
        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == userLogin.Email))!.Id;
        var questionId = (await _context.Questions.FirstOrDefaultAsync(q => q.UserId == userId))!.Id;
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.GetAsync($"/api/Visitor/questions/{questionId}/details");
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    #endregion
    
    #region /api/Visitor/answer

    [Fact]
    public async Task AnswerAQuestion_Authorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
        };
        var questionId = (await _context.Questions.FirstOrDefaultAsync())!.Id;
        var answers = await _context.Answers.Where(a => a.QuestionId == questionId).ToListAsync();
        var answer = new AnswerRequestDto
        {
            answerIds =
            [
                answers.First().Id
            ],
            questionId = questionId
        };
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.PostAsJsonAsync("/api/Visitor/answer", answer);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
    
    [Fact]
    public async Task AnswerAQuestion_UnAuthorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        
        var questionId = (await _context.Questions.FirstOrDefaultAsync())!.Id;
        var answers = await _context.Answers.Where(a => a.QuestionId == questionId).ToListAsync();
        var answer = new AnswerRequestDto
        {
            answerIds =
            [
                answers.First().Id
            ],
            questionId = questionId
        };
        
        // Act
        var response = await _client.PostAsJsonAsync("/api/Visitor/answer", answer);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    [Fact]
    public async Task AnswerQuestion_AlreadyAnsweredQuestion()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
        };
        var questionId = (await _context.Questions.FirstOrDefaultAsync())!.Id;
        var answers = await _context.Answers.Where(a => a.QuestionId == questionId).ToListAsync();
        var answer = new AnswerRequestDto
        {
            answerIds =
            [
                answers.First().Id
            ],
            questionId = questionId
        };
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        await _client.PostAsJsonAsync("/api/Visitor/answer", answer);
        answer.answerIds = [answers[1].Id];
        var response = await _client.PostAsJsonAsync("/api/Visitor/answer", answer);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    #endregion
    
    #region /api/Visitor/questions/{questionId}/closedDetails

    [Fact]
    public async Task GetClosedQuestionDetails_Authorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var questionId = (await _context.Questions.FirstOrDefaultAsync(q => q.UserId == userId))!.Id;

        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.GetAsync($"/api/Visitor/questions/{questionId}/closedDetails");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    [Fact]
    public async Task GetClosedQuestionDetails_Unauthorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var questionId = (await _context.Questions.FirstOrDefaultAsync(q => q.UserId == userId))!.Id;

        // Act
        var response = await _client.GetAsync($"/api/Visitor/questions/{questionId}/closedDetails");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task GetClosedQuestionDetails_ActiveQuestion()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin2.Email,
            Password = UserLogin2.Password,
        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin2.Email))!.Id;
        var questionId = (await _context.Questions.FirstOrDefaultAsync(q => q.UserId == userId))!.Id;

        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.GetAsync($"/api/Visitor/questions/{questionId}/closedDetails");
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
    
    #endregion
    
    #region /api/Visitor/questions/{userId}/usersQuestions (Blazor)
    
    [Fact]
    public async Task GetUsersQuestions_Authorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.GetAsync($"/api/Visitor/questions/{userId}/usersQuestions");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    [Fact]
    public async Task GetUsersQuestions_Unauthorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        // Act
        var response = await _client.GetAsync($"/api/Visitor/questions/{userId}/usersQuestions");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    #endregion
    
    #region /api/Visitor/questions/{questionId}/adminDetails/{userId} (Blazor)

    [Fact]
    public async Task GetUsersQuestionAdminDetails_OwnQuestion()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var questionId = (await _context.Questions.FirstOrDefaultAsync(q => q.UserId == userId))!.Id;
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.GetAsync($"/api/Visitor/questions/{questionId}/adminDetails/{userId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    [Fact]
    public async Task GetUsersQuestionAdminDetails_OthersQuestion()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin2.Email,
            Password = UserLogin2.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var otherUserId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin2.Email))!.Id;
        var questionId = (await _context.Questions.FirstOrDefaultAsync(q => q.UserId == userId))!.Id;
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.GetAsync($"/api/Visitor/questions/{questionId}/adminDetails/{otherUserId}");
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    [Fact]
    public async Task GetUsersQuestionAdminDetails_Unauthorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin2.Email,
            Password = UserLogin2.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var otherUserId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin2.Email))!.Id;
        var questionId = (await _context.Questions.FirstOrDefaultAsync(q => q.UserId == userId))!.Id;
        // Act
        var response = await _client.GetAsync($"/api/Visitor/questions/{questionId}/adminDetails/{otherUserId}");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    #endregion
    
    #region /api/Visitor/createNewQuestion

    [Fact]
    public async Task CreateNewQuestion_Authorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var newQuestion = new CreateNewQuestionDto
        {
            UserId = userId,
            Question = "Teszt?",
            StartsAt = DateTime.Now.AddDays(1),
            EndsAt = DateTime.Now.AddDays(2),
            Answers = [
                "Test1!",
                "Test2!"
            ],
            MinAnswers = 1,
            MaxAnswers = 1
        };
        
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.PostAsJsonAsync($"/api/Visitor/createNewQuestion", newQuestion);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    [Fact]
    public async Task CreateNewQuestion_Unauthorized()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var newQuestion = new CreateNewQuestionDto
        {
            UserId = userId,
            Question = "Teszt?",
            StartsAt = DateTime.Now.AddDays(1),
            EndsAt = DateTime.Now.AddDays(2),
            Answers = [
                "Test1!",
                "Test2!"
            ],
            MinAnswers = 1,
            MaxAnswers = 1
        };
        
        // Act
        var response = await _client.PostAsJsonAsync($"/api/Visitor/createNewQuestion", newQuestion);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    [Fact]
    public async Task CreateNewQuestion_WithNoQuestionText()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var newQuestion = new CreateNewQuestionDto
        {
            UserId = userId,
            Question = "",
            StartsAt = DateTime.Now.AddDays(1),
            EndsAt = DateTime.Now.AddDays(2),
            Answers = [
                "Test1!",
                "Test2!"
            ],
            MinAnswers = 1,
            MaxAnswers = 1
        };
        
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.PostAsJsonAsync($"/api/Visitor/createNewQuestion", newQuestion);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    [Fact]
    public async Task CreateNewQuestion_WithWrongDates()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var newQuestion = new CreateNewQuestionDto
        {
            UserId = userId,
            Question = "",
            StartsAt = DateTime.Now.AddDays(-1),
            EndsAt = DateTime.Now.AddDays(-2),
            Answers = [
                "Test1!",
                "Test2!"
            ],
            MinAnswers = 1,
            MaxAnswers = 1
        };
        
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.PostAsJsonAsync($"/api/Visitor/createNewQuestion", newQuestion);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    [Fact]
    public async Task CreateNewQuestion_WithWrongAnswers()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var newQuestion = new CreateNewQuestionDto
        {
            UserId = userId,
            Question = "",
            StartsAt = DateTime.Now.AddDays(1),
            EndsAt = DateTime.Now.AddDays(2),
            Answers = [
                "Test1!",
            ],
            MinAnswers = 1,
            MaxAnswers = 1
        };
        
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.PostAsJsonAsync($"/api/Visitor/createNewQuestion", newQuestion);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    [Fact]
    public async Task CreateNewQuestion_WithWrongMinMaxAnswers()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var _context = scopedServices.GetRequiredService<QuestionsDbContext>();
        var userLogin = new LoginRequestDto
        {
            Email = UserLogin1.Email,
            Password = UserLogin1.Password,
            FromAdminPortal = true,

        };
        var userId = (await _context.Users.FirstOrDefaultAsync(u => u.Email == UserLogin1.Email))!.Id;
        var newQuestion = new CreateNewQuestionDto
        {
            UserId = userId,
            Question = "",
            StartsAt = DateTime.Now.AddDays(1),
            EndsAt = DateTime.Now.AddDays(2),
            Answers = [
                "Test1!",
                "Test2!"
            ],
            MinAnswers = 4,
            MaxAnswers = 3
        };
        
        // Act
        await _client.PostAsJsonAsync("/api/user/login", userLogin);
        var response = await _client.PostAsJsonAsync($"/api/Visitor/createNewQuestion", newQuestion);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(response.Content);
    }
    
    #endregion
    
    #region Seeders
    private void SeedUsers(UserManager<User> userManager)
    {
        var user = userManager.FindByEmailAsync(UserLogin1.Email).Result;
        if (user == null)
        {
            user = new User { UserName = UserLogin1.Email, Email = UserLogin1.Email, Name = UserLogin1.Email };
            userManager.CreateAsync(user, UserLogin1.Password).Wait();
        }
        user = userManager.FindByEmailAsync(UserLogin2.Email).Result;
        if (user == null)
        {
            user = new User { UserName = UserLogin2.Email, Email = UserLogin2.Email, Name = UserLogin2.Email };
            userManager.CreateAsync(user, UserLogin2.Password).Wait();
        }
        user = userManager.FindByEmailAsync(UserLogin3.Email).Result;
        if (user == null)
        {
            user = new User { UserName = UserLogin3.Email, Email = UserLogin3.Email, Name = UserLogin3.Email };
            userManager.CreateAsync(user, UserLogin3.Password).Wait();
        }
    }

    private async Task SeedQuestionsAndAnswers(QuestionsDbContext _context)
    {
        
        // QUESTIONS
        var question1 = new DataAccess.Models.Question
        {
            Text = "1: Már nem aktív teszt kérdés?",
            StartDate = DateTime.Now.AddDays(-10),
            EndDate = DateTime.Now.AddDays(-2),
            UserId = _context.Users.FirstOrDefault(u => u.Email == UserLogin1.Email)!.Id,
            MaxAnswers = 2,
            MinAnswers = 1
        };
        await _context.Questions.AddAsync(question1);
        var question2 = new DataAccess.Models.Question
        {
            Text = "2: Még aktív teszt kérdés?",
            StartDate = DateTime.Now.AddDays(-10),
            EndDate = DateTime.Now.AddDays(10),
            UserId = _context.Users.FirstOrDefault(u => u.Email == UserLogin2.Email)!.Id,
            MaxAnswers = 3,
            MinAnswers = 2
        };
        await _context.Questions.AddAsync(question2);
        var question3 = new DataAccess.Models.Question
        {
            Text = "3: Még nem aktív teszt kérdés?",
            StartDate = DateTime.Now.AddDays(10),
            EndDate = DateTime.Now.AddDays(20),
            UserId = _context.Users.FirstOrDefault(u => u.Email == UserLogin3.Email)!.Id,
            MaxAnswers = 2,
            MinAnswers = 1
        };
        await _context.Questions.AddAsync(question3);
        await _context.SaveChangesAsync();
        
        // ANSWERS
        for (int i = 0; i < 4; ++i)
        {
            var answer = new Answer
            {
                QuestionId = _context.Questions.FirstOrDefault(q => q.Id == question1.Id)!.Id,
                Text = $"Test answer number 1:{i}",
                Count = 0
            };
            _context.Answers.Add(answer);
        }
        
        for (int i = 0; i < 4; ++i)
        {
            var answer = new Answer
            {
                QuestionId = _context.Questions.FirstOrDefault(q => q.Id == question2.Id)!.Id,
                Text = $"Test answer number 2:{i}",
                Count = 0
            };
            _context.Answers.Add(answer);
        }
        for (int i = 0; i < 4; ++i)
        {
            var answer = new Answer
            {
                QuestionId = _context.Questions.FirstOrDefault(q => q.Id == question3.Id)!.Id,
                Text = $"Test answer number 3:{i}",
                Count = 0
            };
            _context.Answers.Add(answer);
        }
        await _context.SaveChangesAsync();
    }

    //public void SeedAnsweredByUsers(QuestionsDbContext _context)
    //{
        
    //}
    
    private void SeedRoles(RoleManager<UserRole> roleManager)
    {
        foreach (var roleName in Enum.GetNames(typeof(Role)))
        {
            if (!roleManager.RoleExistsAsync(roleName).Result)
            {
                roleManager.CreateAsync(new UserRole { Name = roleName }).Wait();
            }
        }
    }
    #endregion
    
    #region Helpers
    public void Dispose()
    {
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var db = scopedServices.GetRequiredService<QuestionsDbContext>();
        db.Database.EnsureDeleted();

        _factory.Dispose();
        _client.Dispose();
    }
    #endregion
}