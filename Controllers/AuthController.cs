using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VetManagerAPI.Data;
using VetManagerAPI.DTOs;
using VetManagerAPI.Models;

namespace VetManagerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(VetDbContext db, IConfiguration config) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await db.Usuarios
            .FirstOrDefaultAsync(u => u.Username == dto.Username && u.Activo);

        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized(new { error = "Credenciales inválidas" });

        return Ok(GenerateToken(user));
    }

    // Cambiar contraseña propia
    [HttpPut("password")]
    [Authorize]
    public async Task<IActionResult> CambiarPassword([FromBody] CambiarPasswordDto dto)
    {
        var username = User.Identity?.Name;
        var user = await db.Usuarios.FirstOrDefaultAsync(u => u.Username == username);
        if (user is null) return NotFound();

        if (!BCrypt.Net.BCrypt.Verify(dto.PasswordActual, user.PasswordHash))
            return BadRequest(new { error = "La contraseña actual es incorrecta" });

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NuevoPassword, workFactor: 12);
        await db.SaveChangesAsync();
        return Ok(new { message = "Contraseña actualizada correctamente" });
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private LoginResponseDto GenerateToken(Usuario user)
    {
        var key    = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds  = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expira = DateTime.UtcNow.AddHours(8);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Rol),
            new Claim("uid", user.Id.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: expira,
            signingCredentials: creds
        );

        return new LoginResponseDto(
            new JwtSecurityTokenHandler().WriteToken(token),
            expira,
            user.Username,
            user.Rol
        );
    }
}
