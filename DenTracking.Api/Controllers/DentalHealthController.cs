using DenTracking.Api.Common;
using DenTracking.Api.Models;
using DenTracking.Api.Models.Dental;
using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DenTracking.Api.Controllers;

[ApiController]
[Route("api/dental")]
[Authorize]
public class DentalHealthController : ControllerBase
{
    private readonly IGoalService _goalService;
    private readonly IEntryService _entryService;
    private readonly IRecommendationService _recommendationService;
    private readonly IUserService _userService;

    public DentalHealthController(
        IGoalService goalService,
        IEntryService entryService,
        IRecommendationService recommendationService,
        IUserService userService)
    {
        _goalService = goalService;
        _entryService = entryService;
        _recommendationService = recommendationService;
        _userService = userService;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<DentalSummaryResponse>> GetSummary(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId <= 0)
        {
            return Unauthorized();
        }

        var user = await _userService.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return NotFound(ApiResult.Fail("Kullanici bulunamadi."));
        }

        var entries = await _entryService.GetLast7DaysSummaryAsync(userId, cancellationToken);
        var recommendation = await _recommendationService.GetRandomActiveAsync(cancellationToken);

        return Ok(new
        {
            fullName = user.FullName,
            last7DaysEntries = entries,
            dailyRecommendation = recommendation
        });
    }

    [HttpGet("goals")]
    public async Task<IActionResult> GetGoals(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId <= 0)
        {
            return Unauthorized();
        }

        var goals = await _goalService.GetUserGoalsAsync(userId, cancellationToken);
        return Ok(goals);
    }

    [HttpPost("goals")]
    public async Task<ActionResult<ApiResult>> CreateGoal([FromBody] CreateGoalRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var userId = User.GetUserId();
        if (userId <= 0)
        {
            return Unauthorized();
        }

        var result = await _goalService.CreateGoalAsync(new GoalCreateDto
        {
            UserId = userId,
            Title = request.Title,
            Description = request.Description,
            Period = request.Period,
            Importance = request.Importance
        }, cancellationToken);

        if (!result.Success)
        {
            return BadRequest(ApiResult.Fail(result.Message));
        }

        return Ok(ApiResult.Ok(result.Message));
    }

    [HttpDelete("goals/{id:int}")]
    public async Task<ActionResult<ApiResult>> DeleteGoal(int id, [FromQuery] bool confirmed = false, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        if (userId <= 0)
        {
            return Unauthorized();
        }

        var result = await _goalService.DeleteGoalAsync(userId, id, confirmed, cancellationToken);
        if (!result.Success)
        {
            return BadRequest(new
            {
                success = false,
                message = result.Message,
                requiresConfirmation = result.RequiresConfirmation
            });
        }

        return Ok(ApiResult.Ok(result.Message));
    }

    [HttpPost("status")]
    public async Task<ActionResult<ApiResult>> CreateStatus([FromBody] CreateStatusRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var userId = User.GetUserId();
        if (userId <= 0)
        {
            return Unauthorized();
        }

        var result = await _entryService.CreateEntryAsync(new GoalEntryCreateDto
        {
            UserId = userId,
            GoalId = request.GoalId,
            EntryDate = request.EntryDate,
            EntryTime = request.EntryTime,
            DurationMinutes = request.DurationMinutes,
            Applied = request.Applied
        }, cancellationToken);

        if (!result.Success)
        {
            return BadRequest(ApiResult.Fail(result.Message));
        }

        return Ok(ApiResult.Ok(result.Message));
    }

    [HttpGet("status/7days")]
    public async Task<IActionResult> GetLast7DaysStatus(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId <= 0)
        {
            return Unauthorized();
        }

        var entries = await _entryService.GetLast7DaysSummaryAsync(userId, cancellationToken);
        return Ok(entries);
    }
}
