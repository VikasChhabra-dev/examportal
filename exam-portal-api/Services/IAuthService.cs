using ExamPortal.Api.DTOs.Auth;

namespace ExamPortal.Api.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
}
