using DenTracking.Business.DTOs;

namespace DenTracking.Api.Services;

public interface IJwtTokenGenerator
{
    string GenerateToken(LoginResultDto loginResult);
}
