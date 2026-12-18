using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ritmo.Api.Contracts;
using Ritmo.Api.Extensions;
using Ritmo.Domain.Models;
using Ritmo.Infrastructure.Data;

namespace Ritmo.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/profile")]
public class ProfileController : ControllerBase
{
    private readonly RitmoDbContext _db;

    public ProfileController(RitmoDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<UserProfileDto>> Get()
    {
        var userId = User.GetUserId();
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
        if (user is null) return NotFound();

        var profile = await _db.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId);
        if (profile is null)
        {
            profile = new UserProfile { UserId = userId, WeightUnit = WeightUnit.Kg, UpdatedAt = DateTime.UtcNow };
            _db.UserProfiles.Add(profile);
            await _db.SaveChangesAsync();
        }

        return Ok(ToDto(user, profile));
    }

    [HttpPut]
    public async Task<ActionResult<UserProfileDto>> Update(UpdateProfileRequest request)
    {
        var userId = User.GetUserId();
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == userId);
        if (user is null) return NotFound();

        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return BadRequest(new { message = "Nome é obrigatório." });
        }

        if (!Enum.TryParse<WeightUnit>(request.WeightUnit, true, out var unit))
        {
            return BadRequest(new { message = "Unidade de carga inválida." });
        }

        var profile = await _db.UserProfiles.FirstOrDefaultAsync(x => x.UserId == userId);
        if (profile is null)
        {
            profile = new UserProfile { UserId = userId };
            _db.UserProfiles.Add(profile);
        }

        user.FullName = request.FullName.Trim();
        profile.WeightUnit = unit;
        profile.RestTimerSoundEnabled = request.RestTimerSoundEnabled;
        profile.RestTimerVibrationEnabled = request.RestTimerVibrationEnabled;
        profile.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(ToDto(user, profile));
    }

    private static UserProfileDto ToDto(User user, UserProfile profile) =>
        new(user.Id, user.FullName, user.Email, profile.WeightUnit.ToString().ToLowerInvariant(), profile.RestTimerSoundEnabled, profile.RestTimerVibrationEnabled);
}
