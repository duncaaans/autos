using AutoServiceApi.Data;
using AutoServiceApi.DTOs;
using AutoServiceApi.Models;
using AutoServiceApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, PasswordService pw, JwtTokenService jwt) : ControllerBase
{
    /// <summary>Reģistrē lietotāju (vienkāršotā versijā var ļaut tikai Customer).</summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        var role = string.IsNullOrWhiteSpace(dto.Role) ? "Customer" : dto.Role;

        if (await db.Users.AnyAsync(u => u.Email == dto.Email))
            return BadRequest("Email already exists.");

        var user = new User
        {
            Email = dto.Email,
            Role = role,
            PasswordHash = pw.Hash(dto.Password)
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var token = jwt.CreateToken(user);
        return Ok(new AuthResponseDto(token, user.Role, user.Id));
    }

    /// <summary>Pieslēgšanās un JWT saņemšana.</summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user is null || !pw.Verify(dto.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials.");

        var token = jwt.CreateToken(user);
        return Ok(new AuthResponseDto(token, user.Role, user.Id));
    }
}
