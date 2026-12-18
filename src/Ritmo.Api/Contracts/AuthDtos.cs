namespace Ritmo.Api.Contracts;

public record UserDto(Guid Id, string FullName, string Email);
public record RegisterRequest(string FullName, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, UserDto User);

public record UserProfileDto(Guid UserId, string FullName, string Email, string WeightUnit, bool RestTimerSoundEnabled, bool RestTimerVibrationEnabled);
public record UpdateProfileRequest(string FullName, string WeightUnit, bool RestTimerSoundEnabled, bool RestTimerVibrationEnabled);
