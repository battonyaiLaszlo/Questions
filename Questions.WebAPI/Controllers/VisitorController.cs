using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Question.Shared.DTOs;
using Questions.DataAccess.Models;
using Questions.DataAccess.Services;

namespace Questions.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitorController : ControllerBase
{
    private readonly IAnsweredByUsersService _answeredByUsersService;
    private readonly IAnswersService _answersService;
    private readonly IMapper _mapper;
    private readonly IQuestionsService _questionsService;
    private readonly IUsersService _usersService;

    public VisitorController(IAnswersService answersService, IAnsweredByUsersService answeredByUsersService,
        IQuestionsService questionsService, IUsersService usersService, IMapper mapper)
    {
        _questionsService = questionsService;
        _usersService = usersService;
        _answersService = answersService;
        _mapper = mapper;
        _answeredByUsersService = answeredByUsersService;
    }

    /// <summary>
    /// Active questions
    /// </summary>
    /// <response code="200">OK</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Unauthorized</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [HttpGet("active")]
    [Authorize]
    public async Task<IActionResult> Index()
    {
        try
        {
            var questions = await _questionsService.GetActiveQuestionsAsync();
            List<QuestionResponseDto> activeQuestions = _mapper.Map<List<QuestionResponseDto>>(questions);
            var answeredQuestions =
                await _answeredByUsersService.GetUsersAnsweredQuestionsByIdAsync(_usersService.GetCurrentUserId()!);

            return Ok(new
            {
                active_questions = activeQuestions,
                answered_by_user = answeredQuestions
            });
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    /// <summary>
    /// Closed questions
    /// </summary>
    /// <response code="200">OK</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Unauthorized</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [HttpGet("closed")]
    [Authorize]
    public async Task<IActionResult> GetClosedQuestions()
    {
        var questions = await _questionsService.GetClosedQuestionsAsync();
        return Ok(new { closed_questions = questions });
    }
    /// <summary>
    /// Active questions details
    /// </summary>
    /// <response code="200">OK</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Unauthorized</response>
    /// <response code="409">Conflict</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpGet("questions/{questionId}/details")]
    [Authorize]
    public async Task<IActionResult> GetQuestionDetails([FromRoute] int questionId)
    {
        if (await _questionsService.IsQuestionClosedAsync(questionId))
            return Conflict();
        var answers = await _answersService.GetAnswersByQuestionIdAsync(questionId);
        var question = await _questionsService.GetQuestionsByIdAsync(questionId);
        if (answers is null || question is null) return NotFound();

        return Ok(
            new
            {
                question = _mapper.Map<QuestionResponseDto>(question),
                answers = _mapper.Map<List<AnswerResponseDto>>(answers)
            });
    }

    /// <summary>
    /// User answers a question
    /// </summary>
    /// <response code="204">No Content</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Unauthorized</response>
    /// <response code="409">Conflict</response>
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPost("answer")]
    [Authorize]
    public async Task<IActionResult> Answer([FromBody] AnswerRequestDto answerRequestDto)
    {
        var userId = _usersService.GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var newRecord = new AnsweredByUser
        {
            UserId = userId,
            QuestionId = answerRequestDto.questionId
        };

        if (await _answeredByUsersService.IsAnsweredByUserAsync(newRecord))
            return Conflict(new { message = "Erre a kérdésre ár válaszoltál!" });

        try
        {
            await _answeredByUsersService.MarkQuestionAsAnsweredByUserAsync(newRecord);
            foreach (var id in answerRequestDto.answerIds)
                await _answersService.AddToAnswerCountAsync(id);
            return NoContent();
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }

    /// <summary>
    /// Shows closed questions details
    /// </summary>
    /// <param name="questionId"></param>
    /// <response code="200">Ok</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Unauthorized</response>
    /// <response code="409">Conflict</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpGet("questions/{questionId}/closedDetails")]
    [Authorize]
    public async Task<IActionResult> GetClosedQuestionsDetails([FromRoute] int questionId)
    {
        if (!await _questionsService.IsQuestionClosedAsync(questionId))
            return Conflict();

        var answers = await _answersService.GetAnswersByQuestionIdAsync(questionId);
        if (answers is null) return NotFound();

        var question = await _questionsService.GetQuestionsByIdAsync(questionId);
        if (question is null) return NotFound();

        var sumCount = 0;
        foreach (var answer in answers) sumCount += answer.Count;
        List<ClosedQuestionAnswerDto> outArray = new List<ClosedQuestionAnswerDto>();
        foreach (var answer in answers)
        {
            var answerDto = new ClosedQuestionAnswerDto
            {
                Text = answer.Text,
                Count = answer.Count,
                Ratio = sumCount > 0 ? ((float)answer.Count / sumCount) : 0
            };
            outArray.Add(answerDto);
        }

        return Ok(new
        {
            question = question.Text,
            answers = outArray
        });
    }

    /// <summary>
    /// Shows user's question on Blazor page
    /// </summary>
    /// <param name="userId"></param>
    /// <response code="200">Ok</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Unauthorized</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [HttpGet("questions/{userId}/usersQuestions")]
    //[Authorize]
    public async Task<IActionResult> GetUsersQuestions([FromRoute] string userId)
    {
        var isUserLoggedIn = await _usersService.IsUserLoggedIn(userId);
        if (!isUserLoggedIn) return Unauthorized();

        var questions = await _questionsService.GetUsersQuestionsAsync(userId);

        if (questions is null) return NotFound(new { message = "Nincs ilyen felhasználó!" });

        var questionsDto = _mapper.Map<List<QuestionResponseDto>>(questions);

        return Ok(questionsDto);
    }

    /// <param name="questionId"></param>
    /// <param name="userId"></param>
    /// <response code="200">OK</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Unauthorized</response>
    /// <response code="409">Conflict</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpGet("questions/{questionId}/adminDetails/{userId}")]
    //[Authorize]
    public async Task<IActionResult> GetQuestion([FromRoute] int questionId, [FromRoute] string userId)
    {
        if (!(await _usersService.IsUserLoggedIn(userId))) return Unauthorized();
        
        var question = await _questionsService.GetQuestionsByIdAsync(questionId);
        
        if (question is null) return BadRequest();
        if (question.UserId != userId) return Conflict();
        
        var emails = await _questionsService.GetUsersOfQuestionAsync(questionId);
        var answers = await _answersService.GetAnswersByQuestionIdAsync(questionId);

        var questionDto = _mapper.Map<QuestionResponseDto>(question);
        var answersListDto = _mapper.Map<List<AnswerResponseDto>>(answers);

        return Ok(new
        {
            question = questionDto, 
            answers = answersListDto,
            emails = emails,
        });
    }
    /// <summary>
    /// Creates new question
    /// </summary>
    /// <param name="createNewQuestionDto"></param>
    /// <response code="200">OK</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Unauthorized</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [HttpPost("createNewQuestion")]
    //[Authorize]
    public async Task<IActionResult> CreateNewQuestion([FromBody] CreateNewQuestionDto createNewQuestionDto)
    {
        var userId = createNewQuestionDto.UserId;
        if (!(await _usersService.IsUserLoggedIn(userId))) return Unauthorized( new { message = "Ismeretlen felhasználó!"});

        string errorMessage = "";
        
        var answers = new List<Answer>();

        foreach (var answer in createNewQuestionDto.Answers)
        {
            if (!string.IsNullOrWhiteSpace(answer))
            {
                var newAnswer = new Answer
                {
                    Text = answer,
                    Count = 0
                };
                
                answers.Add(newAnswer);
            }
        }
        
        //------ VALIDATION START -------\\
        
        // question validation \\
        if (string.IsNullOrWhiteSpace(createNewQuestionDto.Question)) errorMessage += "Kérdés megadása kötelező!<br>";
        
        // Start & End validation \\
        if (string.IsNullOrWhiteSpace((createNewQuestionDto.EndsAt).ToString()) ||
            string.IsNullOrWhiteSpace((createNewQuestionDto.StartsAt).ToString()))
            errorMessage += "Kezdeti és lezáró dátum megadása kötelező! ";
        else if (createNewQuestionDto.StartsAt > createNewQuestionDto.EndsAt) 
            errorMessage += "A megnyitás dátuma nem lehet későbbi a lezárás dátumánál! ";
        else if (createNewQuestionDto.StartsAt <= DateTime.Now || createNewQuestionDto.EndsAt <= DateTime.Now)
            errorMessage += "Mindkét dátumnak jővőbelinek kell lennie! ";
        else if ((createNewQuestionDto.EndsAt - createNewQuestionDto.StartsAt).TotalMinutes < 15)
            errorMessage += "A megnyitás és a lezárás dátuma között minimum 15 percnek el kell telnie! ";
        
        // max & min answers validation \\
        if (string.IsNullOrWhiteSpace((createNewQuestionDto.MinAnswers).ToString()) ||
            string.IsNullOrWhiteSpace((createNewQuestionDto.MaxAnswers).ToString()))
            errorMessage += "Minimum és maximum válaszok számának megadása kötelező! ";
        else if (createNewQuestionDto.MinAnswers > createNewQuestionDto.MaxAnswers)
            errorMessage += "A minimum adahtó válaszok száma nem lehet nagyobb a maximum adható válaszok számánál! ";
        else if (createNewQuestionDto.MinAnswers <= 0)
            errorMessage += "Minimum adahtó válaszok száma legalább 1! ";
        else if (createNewQuestionDto.MaxAnswers > answers.Count)
            errorMessage += "A maximum adható válaszok száma nem lehet nagyobb a válaszok számánál! ";
        
        // answers validation \\
        if (answers.Count() < 2) 
            errorMessage += "Minimum 2 db válasz megadása kötelező! ";
        
        // error if any validation fails \\
        if (errorMessage != "") return BadRequest( new { message = errorMessage });
        
        //------- VALIDATION END --------\\

        var newQuestion = new DataAccess.Models.Question
        {
            Text = createNewQuestionDto.Question,
            StartDate = createNewQuestionDto.StartsAt,
            EndDate = createNewQuestionDto.EndsAt,
            UserId = createNewQuestionDto.UserId,
            MaxAnswers = createNewQuestionDto.MaxAnswers,
            MinAnswers = createNewQuestionDto.MinAnswers,
            Answers = answers,
        };
        await _questionsService.CreateQuestionAsync(newQuestion);

        return Ok( new { message = "Sikeres mentés!" } );
    }
}