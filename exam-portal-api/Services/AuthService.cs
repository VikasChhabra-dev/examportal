using ExamPortal.Api.DTOs.Auth;
using ExamPortal.Api.Repositories;
using ExamPortal.Api.Security;

namespace ExamPortal.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly PasswordHasher _hasher;
    private readonly JwtTokenService _jwt;

    public AuthService(IUserRepository users, PasswordHasher hasher, JwtTokenService jwt)
    {
        _users = users;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var user = await _users.GetByEmailAsync(dto.Email.Trim().ToLower());

        if (user == null || !user.IsActive)
            throw new Exception("Invalid email or password");

        if (!_hasher.Verify(dto.Password, user.PasswordHash))
            throw new Exception("Invalid email or password");

        return new LoginResponseDto
        {
            Token = _jwt.CreateToken(user),
            Role = user.Role,
            FullName = user.FullName,
            Email = user.Email,
            UserId = user.UserId
        };
    }
}
