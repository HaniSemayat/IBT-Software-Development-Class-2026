using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Auth;
using AddisEats.Api.Models.Dtos.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AddisEats.Api.Services.Auth;

public sealed class AuthService
{
    private sealed class StoredRefreshToken
    {
        public string TokenHash { get; init; } = string.Empty;
        public int UserId { get; init; }
        public Guid FamilyId { get; init; }
        public DateTime CreatedAtUtc { get; init; }
        public DateTime ExpiresAtUtc { get; init; }
        public DateTime? RevokedAtUtc { get; set; }
        public string? ReplacedBy { get; set; }
    }

    private readonly object _lock = new();
    private readonly Dictionary<string, User> _usersByPhone =
        new(StringComparer.Ordinal);
    private readonly Dictionary<string, StoredRefreshToken> _refreshTokens =
        new(StringComparer.Ordinal);

    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly JwtOptions _jwt;

    private int _nextUserId = 1;

    public AuthService(
        IPasswordHasher<User> passwordHasher,
        IOptions<JwtOptions> jwtOptions)
    {
        _passwordHasher = passwordHasher;
        _jwt = jwtOptions.Value;

        SeedUser("Demo Customer", "0911234567", "Customer@123", "Customer");
        SeedUser("Demo Restaurant", "0911234568", "Restaurant@123", "Restaurant", isVerified: true);
        SeedUser("Demo Courier", "0911234569", "Courier@123", "Courier");
    }

    public User? Register(string fullName, string phoneNumber, string password)
    {
        lock (_lock)
        {
            if (_usersByPhone.ContainsKey(phoneNumber))
                return null;

            var user = new User
            {
                Id = _nextUserId++,
                FullName = fullName.Trim(),
                PhoneNumber = phoneNumber,
                Role = "Customer"
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(user, password);

            _usersByPhone.Add(user.PhoneNumber, user);
            return user;
        }
    }

    public TokenResponse? Login(string phoneNumber, string password)
    {
        lock (_lock)
        {
            if (!_usersByPhone.TryGetValue(phoneNumber, out var user))
                return null;

            var verification = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                password);

            if (verification == PasswordVerificationResult.Failed)
                return null;

            if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash =
                    _passwordHasher.HashPassword(user, password);
            }

            return CreateTokenPair(user, Guid.NewGuid());
        }
    }

    public TokenResponse? Refresh(string rawRefreshToken)
    {
        lock (_lock)
        {
            var oldHash = HashRefreshToken(rawRefreshToken);

            if (!_refreshTokens.TryGetValue(oldHash, out var stored))
                return null;

            if (stored.RevokedAtUtc.HasValue)
            {
                // Reuse of an already-revoked token compromises its session family.
                RevokeFamily(stored.FamilyId);
                return null;
            }

            if (stored.ExpiresAtUtc <= DateTime.UtcNow)
                return null;

            var user = _usersByPhone.Values.FirstOrDefault(
                candidate => candidate.Id == stored.UserId);

            if (user is null)
                return null;

            var replacement = CreateTokenPair(user, stored.FamilyId);

            stored.RevokedAtUtc = DateTime.UtcNow;
            stored.ReplacedBy = HashRefreshToken(replacement.RefreshToken);

            return replacement;
        }
    }

    public bool Logout(string rawRefreshToken)
    {
        lock (_lock)
        {
            var hash = HashRefreshToken(rawRefreshToken);

            if (!_refreshTokens.TryGetValue(hash, out var stored))
                return false;

            if (!stored.RevokedAtUtc.HasValue)
                stored.RevokedAtUtc = DateTime.UtcNow;

            return true;
        }
    }

    // Call this after a password change to invalidate all refresh sessions.
    public void RevokeAllRefreshTokensForUser(int userId)
    {
        lock (_lock)
        {
            foreach (var token in _refreshTokens.Values.Where(
                         token => token.UserId == userId))
            {
                token.RevokedAtUtc ??= DateTime.UtcNow;
            }
        }
    }

    private void SeedUser(
        string fullName,
        string phoneNumber,
        string password,
        string role,
        bool isVerified = false)
    {
        var user = new User
        {
            Id = _nextUserId++,
            FullName = fullName,
            PhoneNumber = phoneNumber,
            Role = role,
            IsVerified = isVerified
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, password);
        _usersByPhone.Add(phoneNumber, user);
    }

    private TokenResponse CreateTokenPair(User user, Guid familyId)
    {
        var now = DateTime.UtcNow;
        var accessExpires = now.AddMinutes(_jwt.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64),
            new Claim(JwtRegisteredClaimNames.Name, user.FullName),
            new Claim("role", user.Role),
            new Claim("phone", user.PhoneNumber)
        };

        if (user.IsVerified)
        {
            claims.Add(new Claim("verified", "true"));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwt.SigningKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            notBefore: now,
            expires: accessExpires,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);

        var rawRefreshToken = Microsoft.IdentityModel.Tokens.Base64UrlEncoder.Encode(
            RandomNumberGenerator.GetBytes(64));

        var refreshHash = HashRefreshToken(rawRefreshToken);
        var refreshExpires = now.AddDays(_jwt.RefreshTokenDays);

        _refreshTokens.Add(refreshHash, new StoredRefreshToken
        {
            TokenHash = refreshHash,
            UserId = user.Id,
            FamilyId = familyId,
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshExpires
        });

        return new TokenResponse(
            accessToken,
            rawRefreshToken,
            "Bearer",
            _jwt.AccessTokenMinutes * 60,
            refreshExpires);
    }

    private void RevokeFamily(Guid familyId)
    {
        foreach (var token in _refreshTokens.Values.Where(
                     token => token.FamilyId == familyId))
        {
            token.RevokedAtUtc ??= DateTime.UtcNow;
        }
    }

    private static string HashRefreshToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
}

