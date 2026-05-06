using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VetManagerAPI.Data;
using VetManagerAPI.DTOs;
using VetManagerAPI.Models;

namespace VetManagerAPI.Controllers;

[ApiController]
[Authorize]
public class ArchivosController(VetDbContext db, IWebHostEnvironment env) : ControllerBase
{
    private int UsuarioActualId =>
        int.Parse(User.FindFirstValue("uid") ?? "0");

    private string UploadsRoot =>
        Path.Combine(env.ContentRootPath, "uploads");

    // GET /api/mascotas/{mascotaId}/archivos
    [HttpGet("api/mascotas/{mascotaId:int}/archivos")]
    public async Task<IActionResult> Listar(int mascotaId)
    {
        var mascota = await db.Mascotas.FindAsync(mascotaId);
        if (mascota is null) return NotFound(new { error = "Mascota no encontrada" });

        var archivos = await db.Archivos
            .Include(a => a.Usuario)
            .Where(a => a.MascotaId == mascotaId)
            .OrderByDescending(a => a.FechaSubida)
            .Select(a => new ArchivoDto(
                a.Id, a.NombreOriginal, a.ContentType, a.TamanioBytes,
                a.Descripcion, a.FechaSubida, a.Usuario.Username, a.ConsultaId))
            .ToListAsync();

        return Ok(archivos);
    }

    // POST /api/mascotas/{mascotaId}/archivos  (multipart/form-data)
    [HttpPost("api/mascotas/{mascotaId:int}/archivos")]
    [RequestSizeLimit(52_428_800)] // 50 MB
    public async Task<IActionResult> Subir(
        int mascotaId,
        IFormFile archivo,
        [FromForm] string? descripcion,
        [FromForm] int? consultaId)
    {
        var mascota = await db.Mascotas.FindAsync(mascotaId);
        if (mascota is null) return NotFound(new { error = "Mascota no encontrada" });

        if (archivo is null || archivo.Length == 0)
            return BadRequest(new { error = "No se recibió ningún archivo" });

        // Crear carpeta por mascota
        var carpeta = Path.Combine(UploadsRoot, mascotaId.ToString());
        Directory.CreateDirectory(carpeta);

        var ext = Path.GetExtension(archivo.FileName);
        var nombreAlmacenado = $"{Guid.NewGuid()}{ext}";
        var ruta = Path.Combine(carpeta, nombreAlmacenado);

        await using (var stream = System.IO.File.Create(ruta))
            await archivo.CopyToAsync(stream);

        var registro = new ArchivoMascota
        {
            MascotaId        = mascotaId,
            ConsultaId       = consultaId,
            NombreOriginal   = archivo.FileName,
            NombreAlmacenado = nombreAlmacenado,
            ContentType      = archivo.ContentType,
            TamanioBytes     = archivo.Length,
            Descripcion      = descripcion,
            UsuarioId        = UsuarioActualId
        };

        db.Archivos.Add(registro);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Descargar), new { id = registro.Id },
            new ArchivoDto(registro.Id, registro.NombreOriginal, registro.ContentType,
                registro.TamanioBytes, registro.Descripcion, registro.FechaSubida,
                User.Identity!.Name!, registro.ConsultaId));
    }

    // GET /api/archivos/{id}/download
    [HttpGet("api/archivos/{id:int}/download")]
    public async Task<IActionResult> Descargar(int id)
    {
        var archivo = await db.Archivos.FindAsync(id);
        if (archivo is null) return NotFound(new { error = "Archivo no encontrado" });

        var ruta = Path.Combine(UploadsRoot, archivo.MascotaId.ToString(), archivo.NombreAlmacenado);
        if (!System.IO.File.Exists(ruta))
            return NotFound(new { error = "Archivo físico no encontrado" });

        var stream = System.IO.File.OpenRead(ruta);
        return File(stream, archivo.ContentType, archivo.NombreOriginal);
    }

    // DELETE /api/archivos/{id}
    [HttpDelete("api/archivos/{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var archivo = await db.Archivos.FindAsync(id);
        if (archivo is null) return NotFound(new { error = "Archivo no encontrado" });

        var ruta = Path.Combine(UploadsRoot, archivo.MascotaId.ToString(), archivo.NombreAlmacenado);
        if (System.IO.File.Exists(ruta)) System.IO.File.Delete(ruta);

        db.Archivos.Remove(archivo);
        await db.SaveChangesAsync();
        return Ok(new { message = "Archivo eliminado" });
    }
}
