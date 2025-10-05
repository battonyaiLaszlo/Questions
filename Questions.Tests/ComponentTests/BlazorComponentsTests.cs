using AngleSharp.Dom;
using Blazored.LocalStorage;
using Bunit;
using Bunit.TestDoubles;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Questions.Blazor.DTOs;
using Xunit;
using Questions.Blazor.Layout;
using Questions.Blazor.Pages;
using Questions.Blazor.Services;

namespace Questions.Tests.ComponentTests;

public class BlazorComponentsTests : IDisposable
{
    private readonly TestContext _context = new();
    private readonly Mock<IAuthenticationService> _authenticationServiceMock = new();
    private readonly Mock<ILocalStorageService> _localStorageServiceMock = new();
    private readonly Mock<IUsersService> _usersServiceMock = new();
    private readonly FakeNavigationManager _fakeNavigationManager;
    private readonly Mock<IAdminsService> _adminsServiceMock = new();

    public BlazorComponentsTests()
    {
        // _authenticationServiceMock
        //     .Setup(x => x.GetCurrentlyLoggedInUserAsync())
        //     .ReturnsAsync("admin");
        
        _context.Services.AddSingleton<IAuthenticationService>(_authenticationServiceMock.Object);
        _context.Services.AddSingleton<ILocalStorageService>(_localStorageServiceMock.Object);
        _context.Services.AddSingleton<IUsersService>(_usersServiceMock.Object);
        _context.Services.AddSingleton<IAdminsService>(_adminsServiceMock.Object);
        _fakeNavigationManager = _context.Services.GetRequiredService<FakeNavigationManager>();
        _localStorageServiceMock
            .Setup(x => x.GetItemAsync<string>(
                It.Is<string>(k => k == "userId"),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync("2958bbbb-a038-4243-bec4-d68223245873");
        _adminsServiceMock
            .Setup(x => x.GetMyQuestions("2958bbbb-a038-4243-bec4-d68223245873"))!
            .ReturnsAsync(new List<QuestionResponseDto>
            {
                new QuestionResponseDto
                {
                    Id = 1,
                    Text = "Test",
                    StartDate = DateTime.Now.AddDays(-2),
                    EndDate = DateTime.Now.AddDays(2),
                    MinAnswers = 1,
                    MaxAnswers = 2
                }
            });
        _adminsServiceMock
            .Setup(x => x.GetQuestionDetails(It.IsAny<int>(), "2958bbbb-a038-4243-bec4-d68223245873"))
            .ReturnsAsync(new QuestionDetailsResponseDto
            {
                Question = new QuestionResponseDto
                {
                    Text = "Teszt kérdés",
                    StartDate = DateTime.Today.AddDays(-1),
                    EndDate = DateTime.Today.AddDays(5),
                    MinAnswers = 1,
                    MaxAnswers = 3
                },
                Answers = new List<AnswerResponseDto>
                {
                    new AnswerResponseDto { Text = "Első válasz" },
                    new AnswerResponseDto { Text = "Második válasz" }
                },
                Emails = new List<string>
                {
                    "valaszado1@example.com",
                    "valaszado2@example.com"
                }
            });
    }
    
    public void Dispose() => _context.Dispose();

    [Fact]
    public void MenuComponent_ShowsThreeButtons()
    {
        var cut = _context.RenderComponent<MainLayout>();

        var buttons = cut.FindAll("button");
        Assert.Equal(3, buttons.Count);
    }

    [Fact]
    public void GetMyQuestionsPage_ShowsUsersQuestions()
    {
        var cut = _context.RenderComponent<MyQuestions>();
        
        var title = cut.Find(".page-title");
        var questions = cut.FindAll(".question-card");
        
        Assert.Equal("Az Ön kérdései", title.GetInnerText());
        Assert.True(questions.Count > 0);
        
    }

    [Fact]
    public void NavigateToAQuestionDetails_ShowsItsDetailsPage()
    {
        var cut = _context.RenderComponent<Router>(parameters => parameters
            .Add(p => p.AppAssembly, typeof(MainLayout).Assembly)
            .Add(p => p.Found, routeData => builder =>
            {
                builder.OpenComponent<RouteView>(0);
                builder.AddAttribute(1, "RouteData", routeData);
                builder.AddAttribute(2, "DefaultLayout", typeof(MainLayout));
                builder.CloseComponent();
            })
        );

        _fakeNavigationManager.NavigateTo("/QuestionDetails/1");

        cut.WaitForAssertion(() =>
        {
            var titleElements = cut.FindAll("p");
            var h4 = cut.Find("h4");
            Assert.Contains(titleElements, el => el.TextContent.Contains("Teszt kérdés"));
            Assert.True(titleElements.Count > 3);
            Assert.NotNull(h4);
            
        }, timeout: TimeSpan.FromSeconds(5));
    }
    
    [Fact]
    public void NewQuestionPage_RendersSuccessfully()
    {
        var cut = _context.RenderComponent<NewQuestion>();

        cut.WaitForAssertion(() =>
        {
            var title = cut.Find("h3");
            var form = cut.Find("form");
            var formLabels = cut.FindAll("label");
            var formInputs = cut.FindAll("input");
            var button = cut.Find("button");
            var textarea = cut.FindAll("textarea");
            Assert.Contains("Új kérdés", title.TextContent);
            Assert.NotNull(form);
            Assert.Equal(6, formLabels.Count);
            Assert.Equal(5, formInputs.Count);
            Assert.Equal(1, textarea.Count);
            Assert.NotNull(button);
        }, timeout: TimeSpan.FromSeconds(5));
    }
    
    
}