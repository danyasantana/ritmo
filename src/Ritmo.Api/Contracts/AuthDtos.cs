using System.ComponentModel.DataAnnotations;

namespace Ritmo.Api.Contracts;

public record UserDto(Guid Id, string FullName, string Email);
public record RegisterRequest(
    [Required(ErrorMessage = "Nome é obrigatório.")]
    [StringLength(120, ErrorMessage = "Nome deve ter no máximo 120 caracteres.")]
    string FullName,
    [Required(ErrorMessage = "E-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(254, ErrorMessage = "E-mail deve ter no máximo 254 caracteres.")]
    string Email,
    [Required(ErrorMessage = "Senha é obrigatória.")]
    [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    [MaxLength(100, ErrorMessage = "A senha deve ter no máximo 100 caracteres.")]
    string Password);
public record LoginRequest(
    [Required(ErrorMessage = "E-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(254, ErrorMessage = "E-mail deve ter no máximo 254 caracteres.")]
    string Email,
    [Required(ErrorMessage = "Senha é obrigatória.")]
    [MaxLength(100, ErrorMessage = "Senha inválida.")]
    string Password);
public record AuthResponse(string Token, UserDto User);
public record ChangePasswordRequest(
    [Required(ErrorMessage = "Senha atual é obrigatória.")]
    [MaxLength(100, ErrorMessage = "Senha atual inválida.")]
    string CurrentPassword,
    [Required(ErrorMessage = "Nova senha é obrigatória.")]
    [MinLength(6, ErrorMessage = "A nova senha deve ter pelo menos 6 caracteres.")]
    [MaxLength(100, ErrorMessage = "A nova senha deve ter no máximo 100 caracteres.")]
    string NewPassword);
public record DeleteAccountRequest(
    [Required(ErrorMessage = "Senha é obrigatória para excluir a conta.")]
    [MaxLength(100, ErrorMessage = "Senha inválida.")]
    string Password);

public record UserProfileDto(Guid UserId, string FullName, string Email, string WeightUnit, bool RestTimerSoundEnabled, bool RestTimerVibrationEnabled);
public record UpdateProfileRequest(
    [Required(ErrorMessage = "Nome é obrigatório.")]
    [StringLength(120, ErrorMessage = "Nome deve ter no máximo 120 caracteres.")]
    string FullName,
    [Required(ErrorMessage = "Unidade de carga é obrigatória.")]
    [StringLength(10, ErrorMessage = "Unidade de carga inválida.")]
    string WeightUnit,
    bool RestTimerSoundEnabled,
    bool RestTimerVibrationEnabled);
