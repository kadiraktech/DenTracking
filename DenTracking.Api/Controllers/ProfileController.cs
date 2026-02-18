using DenTracking.Api.Common;
using DenTracking.Api.Models;
using DenTracking.Api.Models.Profile;
using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DenTracking.Api.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IUserService _userService;

    public ProfileController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<ProfileResponse>> Get(CancellationToken cancellationToken)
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

        return Ok(new ProfileResponse
        {
            UserId = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            BirthDate = user.BirthDate
        });
    }

    [HttpPut]
    public async Task<ActionResult<ApiResult>> Update([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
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

        var result = await _userService.UpdateProfileAsync(new ProfileUpdateDto
        {
            UserId = userId,
            Email = request.Email,
            FullName = request.FullName,
            BirthDate = request.BirthDate,
            NewPassword = request.NewPassword
        }, cancellationToken);

        if (!result.Success)
        {
            return BadRequest(ApiResult.Fail(result.Message));
        }

        return Ok(ApiResult.Ok(result.Message));
    }
}
