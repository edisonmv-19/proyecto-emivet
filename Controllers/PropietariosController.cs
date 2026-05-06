using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetManagerAPI.Data;
using VetManagerAPI.DTOs;
using VetManagerAPI.Models;

namespace VetManagerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PropietariosController(VetDbContext db) : ControllerBase
{
    // GET /api/propietarios?search=juan
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var query = db.Propietarios.Include(p => p.Mascotas).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(p =>
                p.Nombre.ToLower().Contains(s) ||
                p.Cedula.Contains(s) ||
                p.Ciudad.ToLower().Contains(s));
        }

        var result = await query.OrderBy(p => p.Nombre).ToListAsync();
        return Ok(result.Select(ToDto));
    }

    // GET /api/propietarios/{cedula}
    [HttpGet("{cedula}")]
    public async Task<IActionResult> GetByCedula(string cedula)
    {
        var p = await db.Propietarios
            .Include(p => p.Mascotas)
            .FirstOrDefaultAsync(p => p.Cedula == cedula);

        return p is null
            ? NotFound(new { error = "Propietario no encontrado" })
            : Ok(ToDto(p));
    }

    // POST /api/propietarios
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePropietarioDto dto)
    {
        if (await db.Propietarios.AnyAsync(p => p.Cedula == dto.Cedula.Trim()))
            return Conflict(new { error = "Ya existe un propietario con esa cédula" });

        var propietario = new Propietario
        {
            Nombre = dto.Nombre.Trim(),
            Cedula = dto.Cedula.Trim(),
            Ciudad = dto.Ciudad.Trim(),
            Edad   = dto.Edad
        };

        foreach (var m in dto.Mascotas ?? [])
            propietario.Mascotas.Add(BuildMascota(m));

        db.Propietarios.Add(propietario);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByCedula), new { cedula = propietario.Cedula }, ToDto(propietario));
    }

    // PUT /api/propietarios/{cedula}
    [HttpPut("{cedula}")]
    public async Task<IActionResult> Update(string cedula, [FromBody] UpdatePropietarioDto dto)
    {
        var p = await db.Propietarios.FirstOrDefaultAsync(p => p.Cedula == cedula);
        if (p is null) return NotFound(new { error = "Propietario no encontrado" });

        if (dto.Nombre is not null) p.Nombre = dto.Nombre.Trim();
        if (dto.Ciudad is not null) p.Ciudad = dto.Ciudad.Trim();
        if (dto.Edad   is not null) p.Edad   = dto.Edad.Value;

        await db.SaveChangesAsync();
        return Ok(ToDto(p));
    }

    // DELETE /api/propietarios/{cedula}
    [HttpDelete("{cedula}")]
    public async Task<IActionResult> Delete(string cedula)
    {
        var p = await db.Propietarios.FirstOrDefaultAsync(p => p.Cedula == cedula);
        if (p is null) return NotFound(new { error = "Propietario no encontrado" });

        db.Propietarios.Remove(p);
        await db.SaveChangesAsync();
        return Ok(new { message = "Propietario eliminado correctamente" });
    }

    // POST /api/propietarios/{cedula}/mascotas
    [HttpPost("{cedula}/mascotas")]
    public async Task<IActionResult> AddMascota(string cedula, [FromBody] CreateMascotaDto dto)
    {
        var p = await db.Propietarios.Include(p => p.Mascotas)
            .FirstOrDefaultAsync(p => p.Cedula == cedula);
        if (p is null) return NotFound(new { error = "Propietario no encontrado" });

        var mascota = BuildMascota(dto);
        p.Mascotas.Add(mascota);
        await db.SaveChangesAsync();

        return CreatedAtAction(null, ToMascotaDto(mascota));
    }

    // PUT /api/propietarios/{cedula}/mascotas/{id}
    [HttpPut("{cedula}/mascotas/{id:int}")]
    public async Task<IActionResult> UpdateMascota(string cedula, int id, [FromBody] UpdateMascotaDto dto)
    {
        var m = await db.Mascotas
            .Include(m => m.Propietario)
            .FirstOrDefaultAsync(m => m.Id == id && m.Propietario.Cedula == cedula);
        if (m is null) return NotFound(new { error = "Mascota no encontrada" });

        if (dto.Nombre  is not null) m.Nombre  = dto.Nombre.Trim();
        if (dto.Especie is not null) m.Especie = dto.Especie;
        if (dto.Sexo    is not null) m.Sexo    = dto.Sexo;
        if (dto.Raza    is not null) m.Raza    = dto.Raza.Trim();
        if (dto.Edad    is not null) m.Edad    = dto.Edad.Value;
        if (dto.PesoKg  is not null) m.PesoKg  = dto.PesoKg.Value;

        await db.SaveChangesAsync();
        return Ok(ToMascotaDto(m));
    }

    // DELETE /api/propietarios/{cedula}/mascotas/{id}
    [HttpDelete("{cedula}/mascotas/{id:int}")]
    public async Task<IActionResult> DeleteMascota(string cedula, int id)
    {
        var m = await db.Mascotas
            .Include(m => m.Propietario)
            .FirstOrDefaultAsync(m => m.Id == id && m.Propietario.Cedula == cedula);
        if (m is null) return NotFound(new { error = "Mascota no encontrada" });

        db.Mascotas.Remove(m);
        await db.SaveChangesAsync();
        return Ok(new { message = "Mascota eliminada" });
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private static PropietarioDto ToDto(Propietario p) => new(
        p.Id, p.Nombre, p.Cedula, p.Ciudad, p.Edad, p.CreadoEn,
        p.Mascotas.Select(ToMascotaDto).ToList());

    private static MascotaDto ToMascotaDto(Mascota m) => new(
        m.Id, m.Nombre, m.Edad, m.EdadMeses,
        m.Especie, m.Sexo, m.Raza, m.PesoKg, m.PesoGr, m.CreadoEn);

    private static Mascota BuildMascota(CreateMascotaDto dto) => new()
    {
        Nombre  = dto.Nombre.Trim(),
        Especie = dto.Especie,
        Sexo    = dto.Sexo,
        Raza    = dto.Raza.Trim(),
        Edad    = dto.Edad,
        PesoKg  = dto.PesoKg
    };
}
