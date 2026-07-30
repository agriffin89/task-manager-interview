using TaskManager.Application.Common;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Models;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public sealed class AuthService(IUserRepository users, IPasswordService passwords, ITokenService tokens)
{
    public async Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return ServiceResult<AuthResponse>.Fail("Username and password are required.", ServiceErrorType.Validation);
        var username = request.Username.Trim().ToLowerInvariant();
        if (await users.GetByUsernameAsync(username, ct) is not null)
            return ServiceResult<AuthResponse>.Fail("Username already exists.", ServiceErrorType.Conflict);
        var user = new User { Username = username, PasswordHash = passwords.Hash(request.Password) };
        await users.AddAsync(user, ct); await users.SaveChangesAsync(ct);
        return ServiceResult<AuthResponse>.Ok(new AuthResponse(tokens.CreateToken(user), user.Username));
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var user = await users.GetByUsernameAsync(username, ct);
        if (user is null || !passwords.Verify(request.Password, user.PasswordHash))
            return ServiceResult<AuthResponse>.Fail("Invalid username or password.", ServiceErrorType.Unauthorized);
        return ServiceResult<AuthResponse>.Ok(new AuthResponse(tokens.CreateToken(user), user.Username));
    }
}
