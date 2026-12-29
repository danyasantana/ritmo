using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ritmo.Api.Contracts;
using Ritmo.Api.Extensions;
using Ritmo.Api.Services;
using Ritmo.Domain.Models;
using Ritmo.Infrastructure.Data;
using Ritmo.Infrastructure.Security;

namespace Ritmo.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly RitmoDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly JwtService _jwt;

    public AuthController(RitmoDbContext db, IPasswordHasher hasher, JwtService jwt)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Nome, e-mail e senha são obrigatórios." });
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            return Conflict(new { message = "Já existe um usuário com este e-mail." });
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new AuthResponse(_jwt.Generate(user), new UserDto(user.Id, user.FullName, user.Email)));
    }

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "E-mail ou senha inválidos." });
        }

        return Ok(new AuthResponse(_jwt.Generate(user), new UserDto(user.Id, user.FullName, user.Email)));
    }

    [Authorize]
    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var userId = User.GetUserId();
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == userId);
        if (user is null) return Unauthorized();

        if (request.NewPassword.Length is < 6 or > 100)
        {
            return BadRequest(new { message = "A nova senha deve ter entre 6 e 100 caracteres." });
        }

        if (!_hasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return BadRequest(new { message = "Senha atual inválida." });
        }

        user.PasswordHash = _hasher.Hash(request.NewPassword);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize]
    [HttpDelete("account")]
    public async Task<IActionResult> DeleteAccount(DeleteAccountRequest request)
    {
        var userId = User.GetUserId();
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == userId);
        if (user is null) return Unauthorized();

        if (!_hasher.Verify(request.Password, user.PasswordHash))
        {
            return BadRequest(new { message = "Senha inválida." });
        }

        await using var transaction = _db.Database.IsRelational()
            ? await _db.Database.BeginTransactionAsync()
            : null;

        var sessions = await _db.WorkoutSessions.Where(x => x.UserId == userId).ToListAsync();
        var schedule = await _db.WeeklyScheduleEntries.Where(x => x.UserId == userId).ToListAsync();
        var plans = await _db.WorkoutPlans.Where(x => x.UserId == userId).ToListAsync();
        _db.WorkoutSessions.RemoveRange(sessions);
        _db.WeeklyScheduleEntries.RemoveRange(schedule);
        _db.WorkoutPlans.RemoveRange(plans);
        await _db.SaveChangesAsync();

        var exercises = await _db.Exercises.Where(x => x.OwnerUserId == userId).ToListAsync();
        var profile = await _db.UserProfiles.FirstOrDefaultAsync(x => x.UserId == userId);
        if (profile is not null) _db.UserProfiles.Remove(profile);
        _db.Exercises.RemoveRange(exercises);
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        if (transaction is not null) await transaction.CommitAsync();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = User.GetUserId();
        var user = await _db.Users.FindAsync(userId);
        if (user is null)
        {
            return Unauthorized();
        }

        return Ok(new UserDto(user.Id, user.FullName, user.Email));
    }
}