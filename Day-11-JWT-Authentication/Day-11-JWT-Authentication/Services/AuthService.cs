using Day11JwtAuthentication.Contracts;
using Day11JwtAuthentication.Data;
using Day11JwtAuthentication.Models;

namespace Day11JwtAuthentication.Services;

public sealed class AuthService(
    InMemoryAuthStore store,
    PasswordHasher hasher,
    TokenService tokens,
    ILogger<AuthService> logger)
{
    public (bool Success, string Error, AuthResponse? Response) Register(RegisterRequest request)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email.Trim(),
            PasswordHash = hasher.Hash(request.Password),
            Role = "Customer"
        };
        if (!store.TryAddUser(user)) return (false, "An account with that email already exists.", null);
        logger.LogInformation("Registered user {UserId} with role {Role}", user.Id, user.Role);
        return (true, "", IssueTokens(user));
    }

    public (bool Success, string Error, AuthResponse? Response) Login(LoginRequest request)
    {
        var user = store.FindUserByEmail(request.Email.Trim());
        if (user is null || !hasher.Verify(request.Password, user.PasswordHash))
            return (false, "Invalid email or password.", null);

        logger.LogInformation("Successful login for user {UserId}", user.Id);
        return (true, "", IssueTokens(user));
    }

    public (bool Success, string Error, AuthResponse? Response) Refresh(string plainRefreshToken)
    {
        var hash = TokenService.HashRefreshToken(plainRefreshToken);
        var existing = store.FindRefreshToken(hash);
        if (existing is null || !existing.IsActive)
            return (false, "Refresh token is invalid, expired, or already used.", null);

        var user = store.FindUser(existing.UserId);
        if (user is null) return (false, "Refresh token is invalid.", null);

        // Revoke the old token before issuing a replacement: a token can be used only once.
        existing.RevokedAtUtc = DateTimeOffset.UtcNow;
        var issued = IssueTokens(user);
        existing.ReplacedByTokenHash = TokenService.HashRefreshToken(issued.RefreshToken);
        logger.LogInformation("Refresh token rotated for user {UserId}", user.Id);
        return (true, "", issued);
    }

    public bool Logout(string plainRefreshToken)
    {
        var existing = store.FindRefreshToken(TokenService.HashRefreshToken(plainRefreshToken));
        if (existing is null || !existing.IsActive) return false;
        existing.RevokedAtUtc = DateTimeOffset.UtcNow;
        logger.LogInformation("Refresh token revoked for user {UserId}", existing.UserId);
        return true;
    }

    // Call this from a future password-change flow after updating the password hash.
    public void RevokeAllSessionsForUser(Guid userId) => store.RevokeAllRefreshTokens(userId);

    private AuthResponse IssueTokens(User user)
    {
        var access = tokens.CreateAccessToken(user);
        var refresh = tokens.CreateRefreshToken();
        store.AddRefreshToken(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refresh.Hash,
            ExpiresAtUtc = refresh.ExpiresAtUtc
        });
        return new AuthResponse(access.Token, access.ExpiresAtUtc, refresh.PlainText, refresh.ExpiresAtUtc);
    }
}
