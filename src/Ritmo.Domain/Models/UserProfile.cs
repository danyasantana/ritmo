namespace Ritmo.Domain.Models;

public class UserProfile
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public WeightUnit WeightUnit { get; set; } = WeightUnit.Kg;
    public bool RestTimerSoundEnabled { get; set; } = true;
    public bool RestTimerVibrationEnabled { get; set; } = true;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public enum WeightUnit
{
    Kg = 0,
    Lb = 1
}
