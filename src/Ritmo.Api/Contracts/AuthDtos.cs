using System.ComponentModel.DataAnnotations;

namespace Ritmo.Api.Contracts;

public record UserDto(Guid Id, string FullName, string Email);
public record RegisterRequest(
    [Required(ErrorMessage = "Nome é obrigatório.")] string FullName,
    [Required(ErrorMessage = "E-mail é obrigatório.")] string Email,
    [Required(ErrorMessage = "Senha é obrigatória.")] string Password);
public record LoginRequest(
    [Required(ErrorMessage = "E-mail é obrigatório.")] string Email,
    [Required(ErrorMessage = "Senha é obrigatória.")] string Password);
public record AuthResponse(string Token, UserDto User);
public record ChangePasswordRequest(
    [Required(ErrorMessage = "Senha atual é obrigatória.")] string CurrentPassword,
    [Required(ErrorMessage = "Nova senha é obrigatória.")] string NewPassword);
public record DeleteAccountRequest(
    [Required(ErrorMessage = "Senha é obrigatória para excluir a conta.")] string Password);

public record UserProfileDto(Guid UserId, string FullName, string Email, string WeightUnit, bool RestTimerSoundEnabled, bool RestTimerVibrationEnabled);
public record UpdateProfileRequest(string FullName, string WeightUnit, bool RestTimerSoundEnabled, bool RestTimerVibrationEnabled);
