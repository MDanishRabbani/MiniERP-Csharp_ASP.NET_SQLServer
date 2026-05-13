namespace MiniErp.Application.DTOs;

public record RegisterRequest(string Username, string Password, string Role = "User");
public record LoginRequest(string Username, string Password);
public record AuthResponse(string Username, string Role, string Token);
