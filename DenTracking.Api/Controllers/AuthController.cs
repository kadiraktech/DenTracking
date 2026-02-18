using DenTracking.Api.Models;
using DenTracking.Api.Models.Auth;
using DenTracking.Api.Options;
using DenTracking.Api.Services;
using DenTracking.Business.Contracts;
using DenTracking.Business.DTOs;
using System.Net.Mail;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DenTracking.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IEmailService _emailService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly JwtOptions _jwtOptions;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthService authService,
        IEmailService emailService,
        IJwtTokenGenerator jwtTokenGenerator,
        IOptions<JwtOptions> jwtOptions,
        IWebHostEnvironment environment,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _emailService = emailService;
        _jwtTokenGenerator = jwtTokenGenerator;
        _jwtOptions = jwtOptions.Value;
        _environment = environment;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = await _authService.RegisterAsync(new RegisterDto
        {
            Email = request.Email,
            Password = request.Password,
            FullName = request.FullName,
            BirthDate = request.BirthDate
        }, cancellationToken);

        if (!result.Success)
        {
            if (result.Message.Contains("veritabani", StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(500, new AuthResponse { Success = false, Message = result.Message });
            }

            return BadRequest(new AuthResponse { Success = false, Message = result.Message });
        }

        return Ok(new AuthResponse { Success = true, Message = result.Message });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = await _authService.LoginAsync(new LoginDto
        {
            Email = request.Email,
            Password = request.Password
        }, cancellationToken);

        if (!result.Success)
        {
            return Unauthorized(new AuthResponse { Success = false, Message = result.Message });
        }

        var token = _jwtTokenGenerator.GenerateToken(result);

        return Ok(new AuthResponse
        {
            Success = true,
            Message = result.Message,
            AccessToken = token,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes),
            UserId = result.UserId,
            Email = result.Email,
            FullName = result.FullName
        });
    }

    [HttpGet("test-email")]
    public async Task<ActionResult<object>> TestEmail([FromQuery] string toEmail, CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment())
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(toEmail))
        {
            return BadRequest(ApiResult.Fail("toEmail query parametresi zorunludur."));
        }

        return await SendTestEmailAsync(toEmail, cancellationToken);
    }

    [HttpPost("test-email")]
    public async Task<ActionResult<object>> TestEmailPost([FromBody] TestEmailRequest request, CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment())
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        return await SendTestEmailAsync(request.ToEmail, cancellationToken);
    }

    private async Task<ActionResult<object>> SendTestEmailAsync(string toEmail, CancellationToken cancellationToken)
    {
        try
        {
            const string subject = "DenTracking SMTP Test";
            const string body = "<p>SMTP test e-postasi basariyla gonderildi.</p>";
            await _emailService.SendHtmlEmailAsync(toEmail, subject, body, cancellationToken);
            return Ok(ApiResult.Ok("Test e-postasi basariyla gonderildi."));
        }
        catch (Exception ex)
        {
            var smtpException = FindSmtpException(ex);
            var diagnostics = new
            {
                success = false,
                exceptionType = ex.GetType().FullName,
                smtpStatusCode = smtpException?.StatusCode.ToString(),
                message = ex.Message,
                innerMessage = ex.InnerException?.Message,
                innerChain = BuildInnerExceptionChain(ex),
                hint = BuildHint(smtpException, ex.Message)
            };

            _logger.LogError(
                ex,
                "SMTP test email failed for {ToEmail}. ExceptionType:{ExceptionType} SmtpStatusCode:{SmtpStatusCode} Message:{ErrorMessage} Inner:{InnerMessage} InnerChain:{InnerChain} Hint:{Hint} Details:{ErrorDetails}",
                MaskEmail(toEmail),
                diagnostics.exceptionType,
                diagnostics.smtpStatusCode ?? "N/A",
                ex.Message,
                ex.InnerException?.Message,
                diagnostics.innerChain,
                diagnostics.hint,
                ex.ToString());

            if (_environment.IsDevelopment())
            {
                return StatusCode(500, diagnostics);
            }

            return StatusCode(500, ApiResult.Fail("Test e-postasi gonderilemedi. SMTP ayarlarini kontrol edin."));
        }
    }

    private static string MaskEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return "***";
        }

        var parts = email.Split('@', 2);
        if (parts[0].Length <= 2)
        {
            return $"**@{parts[1]}";
        }

        return $"{parts[0][0]}***{parts[0][^1]}@{parts[1]}";
    }

    private static SmtpException? FindSmtpException(Exception ex)
    {
        Exception? current = ex;
        var depth = 0;
        while (current is not null && depth < 5)
        {
            if (current is SmtpException smtpException)
            {
                return smtpException;
            }

            current = current.InnerException;
            depth++;
        }

        return null;
    }

    private static string BuildInnerExceptionChain(Exception ex)
    {
        var chain = new List<string>();
        var current = ex.InnerException;
        var depth = 0;

        while (current is not null && depth < 5)
        {
            chain.Add($"{current.GetType().FullName}: {current.Message}");
            current = current.InnerException;
            depth++;
        }

        return chain.Count == 0 ? "none" : string.Join(" => ", chain);
    }

    private static string BuildHint(SmtpException? smtpException, string message)
    {
        var fullText = $"{smtpException?.Message} {message}";
        if (fullText.Contains("535", StringComparison.OrdinalIgnoreCase))
        {
            return "535: Username/Password not accepted. Verify Gmail app password and 2FA.";
        }

        if (fullText.Contains("534", StringComparison.OrdinalIgnoreCase))
        {
            return "534: Gmail account may require browser login/security confirmation.";
        }

        if (fullText.Contains("STARTTLS", StringComparison.OrdinalIgnoreCase))
        {
            return "Server requires STARTTLS. Use smtp.gmail.com:587 with EnableSsl=true.";
        }

        if (fullText.Contains("SSL", StringComparison.OrdinalIgnoreCase) ||
            fullText.Contains("TLS", StringComparison.OrdinalIgnoreCase) ||
            fullText.Contains("handshake", StringComparison.OrdinalIgnoreCase))
        {
            return "TLS/SSL handshake issue. Check network, certificates, and TLS support.";
        }

        return "SMTP send failed. Check host/port/app-password/2FA and API Smtp settings.";
    }
}
