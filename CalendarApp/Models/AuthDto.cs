namespace CalendarApp.Models;

public record LoginRequest(string Email, string Password);
public record TokenResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresUtc);
public record RefreshRequest(string RefreshToken);
