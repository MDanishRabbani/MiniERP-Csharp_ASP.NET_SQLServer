using System.Security.Cryptography;
using System.Text;
using MiniErp.Application.Abstractions;
using MiniErp.Application.DTOs;
using MiniErp.Domain.Entities;

namespace MiniErp.Application.Services;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (existing is not null)
        {
            return null;
        }

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            PasswordHash = HashPassword(request.Password),
            Role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role
        };

        await _userRepository.AddAsync(user, cancellationToken);
        var token = _tokenService.GenerateToken(user);
        return new AuthResponse(user.Username, user.Role, token);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (user is null || user.PasswordHash != HashPassword(request.Password))
        {
            return null;
        }

        var token = _tokenService.GenerateToken(user);
        return new AuthResponse(user.Username, user.Role, token);
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
