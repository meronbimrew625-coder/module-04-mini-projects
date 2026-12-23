using Day11JwtAuthentication.Models;

namespace Day11JwtAuthentication.Data;

// Demo-only in-memory storage. Replace with a database and transactional operations in production.
public sealed class InMemoryAuthStore
{
    private readonly object _gate = new();
    private readonly Dictionary<Guid, User> _users = new();
    private readonly Dictionary<string, RefreshToken> _refreshTokens = new(StringComparer.Ordinal);

    public User? FindUserByEmail(string email)
    {
        lock (_gate) return _users.Values.FirstOrDefault(x =>
            string.Equals(x.Email, email, StringComparison.OrdinalIgnoreCase));
    }

    public User? FindUser(Guid id)
    {
        lock (_gate) return _users.GetValueOrDefault(id);
    }

    public bool TryAddUser(User user)
    {
        lock (_gate)
        {
            if (_users.Values.Any(x => string.Equals(x.Email, user.Email, StringComparison.OrdinalIgnoreCase)))
                return false;
            _users.Add(user.Id, user);
            return true;
        }
    }

    public void AddRefreshToken(RefreshToken token)
    {
        lock (_gate) _refreshTokens[token.TokenHash] = token;
    }

    public RefreshToken? FindRefreshToken(string hash)
    {
        lock (_gate) return _refreshTokens.GetValueOrDefault(hash);
    }

    public void RevokeAllRefreshTokens(Guid userId)
    {
        lock (_gate)
        {
            foreach (var token in _refreshTokens.Values.Where(x => x.UserId == userId && x.RevokedAtUtc is null))
                token.RevokedAtUtc = DateTimeOffset.UtcNow;
        }
    }
}
