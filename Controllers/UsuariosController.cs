using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetManagerAPI.Data;
using VetManagerAPI.DTOs;
using VetManagerAPI.Models;

namespace VetManagerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class UsuariosController(VetDbContext db) : ControllerBase
{
    // GET /api/usuarios
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var usuarios = await db.Usuarios
            .OrderBy(u => u.Username)
            .Select(u => new UsuarioDto(u.Id, u.Username, u.Rol, u.Activo, u.CreadoEn))
            .ToListAsync();
        return Ok(usuarios);
    }

    // POST /api/usuarios
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUsuarioDto dto)
    {
        if (await db.Usuarios.AnyAsync(u => u.Username == dto.Username))
            return Conflict(new { error = "Ya existe un usuario con ese nombre" });

        if (dto.Rol != "admin" && dto.Rol != "veterinario")
            return BadRequest(new { error = "Rol inválido. Usa 'admin' o 'veterinario'" });

        var usuario = new Usuario
        {
            Username     = dto.Username.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12),
            Rol          = dto.Rol,
            Activo       = true
        };

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new UsuarioDto(
            usuario.Id, usuario.Username, usuario.Rol, usuario.Activo, usuario.CreadoEn));
    }

    // PUT /api/usuarios/{id}/estado — activar o desactivar
    [HttpPut("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id)
    {
        var yo = User.Identity?.Name;
        var usuario = await db.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound(new { error = "Usuario no encontrado" });

        if (usuario.Username == yo)
            return BadRequest(new { error = "No puedes desactivarte a ti mismo" });

        // Evitar desactivar al último admin
        if (usuario.Activo && usuario.Rol == "admin")
        {
            var adminsActivos = await db.Usuarios.CountAsync(u => u.Rol == "admin" && u.Activo);
            if (adminsActivos <= 1)
                return BadRequest(new { error = "Debe existir al menos un administrador activo" });
        }

        usuario.Activo = !usuario.Activo;
        await db.SaveChangesAsync();

        return Ok(new UsuarioDto(usuario.Id, usuario.Username, usuario.Rol, usuario.Activo, usuario.CreadoEn));
    }

    // PUT /api/usuarios/{id}/password — resetear contraseña (admin)
    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto dto)
    {
        var usuario = await db.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound(new { error = "Usuario no encontrado" });

        usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NuevoPassword, workFactor: 12);
        await db.SaveChangesAsync();
        return Ok(new { message = "Contraseña reseteada correctamente" });
    }

    // DELETE /api/usuarios/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var yo = User.Identity?.Name;
        var usuario = await db.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound(new { error = "Usuario no encontrado" });

        if (usuario.Username == yo)
            return BadRequest(new { error = "No puedes eliminarte a ti mismo" });

        if (usuario.Rol == "admin")
        {
            var totalAdmins = await db.Usuarios.CountAsync(u => u.Rol == "admin");
            if (totalAdmins <= 1)
                return BadRequest(new { error = "Debe existir al menos un administrador" });
        }

        db.Usuarios.Remove(usuario);
        await db.SaveChangesAsync();
        return Ok(new { message = "Usuario eliminado correctamente" });
    }
}

public record ResetPasswordDto([System.ComponentModel.DataAnnotations.Required,
    System.ComponentModel.DataAnnotations.MinLength(8)] string NuevoPassword);
