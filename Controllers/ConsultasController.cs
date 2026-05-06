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
public class ConsultasController(VetDbContext db) : ControllerBase
{
    private int UsuarioActualId =>
        int.Parse(User.FindFirstValue("uid") ?? "0");

    // GET /api/mascotas/{mascotaId}/consultas
    [HttpGet("api/mascotas/{mascotaId:int}/consultas")]
    public async Task<IActionResult> ListarPorMascota(int mascotaId)
    {
        var mascota = await db.Mascotas.FindAsync(mascotaId);
        if (mascota is null) return NotFound(new { error = "Mascota no encontrada" });

        var consultas = await db.Consultas
            .Include(c => c.Veterinario)
            .Include(c => c.Archivos)
            .Where(c => c.MascotaId == mascotaId)
            .OrderByDescending(c => c.FechaConsulta)
            .Select(c => new ConsultaResumenDto(
                c.Id,
                c.FechaConsulta,
                c.MotivoConsulta,
                c.DiagnosticoDefinitivo,
                c.DiagnosticoPresuntivo,
                c.Veterinario.Username,
                c.Archivos.Count,
                c.TipoConsulta))
            .ToListAsync();

        return Ok(consultas);
    }

    // POST /api/mascotas/{mascotaId}/consultas
    [HttpPost("api/mascotas/{mascotaId:int}/consultas")]
    public async Task<IActionResult> Crear(int mascotaId, [FromBody] CreateConsultaDto dto)
    {
        var mascota = await db.Mascotas.FindAsync(mascotaId);
        if (mascota is null) return NotFound(new { error = "Mascota no encontrada" });

        var consulta = new ConsultaClinica
        {
            MascotaId              = mascotaId,
            UsuarioId              = UsuarioActualId,
            FechaConsulta          = dto.FechaConsulta ?? DateTime.UtcNow,
            MotivoConsulta         = dto.MotivoConsulta.Trim(),
            EnfermedadActual       = dto.EnfermedadActual,
            Alimentacion           = dto.Alimentacion,
            Vacunacion             = dto.Vacunacion,
            Desparasitacion        = dto.Desparasitacion,
            AntecedentesPatologicos = dto.AntecedentesPatologicos,
            AntecedentesCirugias   = dto.AntecedentesCirugias,
            Temperatura            = dto.Temperatura,
            FrecuenciaCardiaca     = dto.FrecuenciaCardiaca,
            FrecuenciaRespiratoria = dto.FrecuenciaRespiratoria,
            PesoConsulta           = dto.PesoConsulta,
            TiempoLlenadoCapilar   = dto.TiempoLlenadoCapilar,
            ColorMucosas           = dto.ColorMucosas,
            EstadoHidratacion      = dto.EstadoHidratacion,
            CondicionCorporal      = dto.CondicionCorporal,
            ExamenFisicoObservaciones = dto.ExamenFisicoObservaciones,
            DiagnosticoPresuntivo  = dto.DiagnosticoPresuntivo,
            DiagnosticoDefinitivo  = dto.DiagnosticoDefinitivo,
            Tratamiento            = dto.Tratamiento,
            Medicamentos           = dto.Medicamentos,
            Observaciones          = dto.Observaciones,
            ProximaCita            = dto.ProximaCita,
            TipoConsulta           = dto.TipoConsulta
        };

        db.Consultas.Add(consulta);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Detalle), new { id = consulta.Id }, new { id = consulta.Id });
    }

    // GET /api/consultas/{id}
    [HttpGet("api/consultas/{id:int}")]
    public async Task<IActionResult> Detalle(int id)
    {
        var c = await db.Consultas
            .Include(c => c.Mascota)
            .Include(c => c.Veterinario)
            .Include(c => c.Archivos).ThenInclude(a => a.Usuario)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (c is null) return NotFound(new { error = "Consulta no encontrada" });

        return Ok(new ConsultaDetalleDto(
            c.Id, c.MascotaId, c.Mascota.Nombre, c.Veterinario.Username,
            c.FechaConsulta,
            c.MotivoConsulta, c.EnfermedadActual, c.Alimentacion,
            c.Vacunacion, c.Desparasitacion, c.AntecedentesPatologicos, c.AntecedentesCirugias,
            c.Temperatura, c.FrecuenciaCardiaca, c.FrecuenciaRespiratoria, c.PesoConsulta,
            c.TiempoLlenadoCapilar, c.ColorMucosas, c.EstadoHidratacion, c.CondicionCorporal,
            c.ExamenFisicoObservaciones,
            c.DiagnosticoPresuntivo, c.DiagnosticoDefinitivo,
            c.Tratamiento, c.Medicamentos, c.Observaciones, c.ProximaCita,
            c.CreadoEn,
            c.TipoConsulta,
            c.Archivos.Select(a => new ArchivoDto(
                a.Id, a.NombreOriginal, a.ContentType, a.TamanioBytes,
                a.Descripcion, a.FechaSubida, a.Usuario.Username, a.ConsultaId)).ToList()
        ));
    }

    // PUT /api/consultas/{id}
    [HttpPut("api/consultas/{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] CreateConsultaDto dto)
    {
        var c = await db.Consultas.FindAsync(id);
        if (c is null) return NotFound(new { error = "Consulta no encontrada" });

        c.FechaConsulta           = dto.FechaConsulta ?? c.FechaConsulta;
        c.MotivoConsulta          = dto.MotivoConsulta.Trim();
        c.EnfermedadActual        = dto.EnfermedadActual;
        c.Alimentacion            = dto.Alimentacion;
        c.Vacunacion              = dto.Vacunacion;
        c.Desparasitacion         = dto.Desparasitacion;
        c.AntecedentesPatologicos = dto.AntecedentesPatologicos;
        c.AntecedentesCirugias    = dto.AntecedentesCirugias;
        c.Temperatura             = dto.Temperatura;
        c.FrecuenciaCardiaca      = dto.FrecuenciaCardiaca;
        c.FrecuenciaRespiratoria  = dto.FrecuenciaRespiratoria;
        c.PesoConsulta            = dto.PesoConsulta;
        c.TiempoLlenadoCapilar    = dto.TiempoLlenadoCapilar;
        c.ColorMucosas            = dto.ColorMucosas;
        c.EstadoHidratacion       = dto.EstadoHidratacion;
        c.CondicionCorporal       = dto.CondicionCorporal;
        c.ExamenFisicoObservaciones = dto.ExamenFisicoObservaciones;
        c.DiagnosticoPresuntivo   = dto.DiagnosticoPresuntivo;
        c.DiagnosticoDefinitivo   = dto.DiagnosticoDefinitivo;
        c.Tratamiento             = dto.Tratamiento;
        c.Medicamentos            = dto.Medicamentos;
        c.Observaciones           = dto.Observaciones;
        c.ProximaCita             = dto.ProximaCita;
        c.TipoConsulta            = dto.TipoConsulta;

        await db.SaveChangesAsync();
        return Ok(new { message = "Consulta actualizada" });
    }

    // DELETE /api/consultas/{id}
    [HttpDelete("api/consultas/{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var c = await db.Consultas.Include(c => c.Archivos).FirstOrDefaultAsync(c => c.Id == id);
        if (c is null) return NotFound(new { error = "Consulta no encontrada" });

        // Eliminar archivos físicos asociados
        foreach (var archivo in c.Archivos)
            EliminarArchivoFisico(archivo.NombreAlmacenado, archivo.MascotaId);

        db.Consultas.Remove(c);
        await db.SaveChangesAsync();
        return Ok(new { message = "Consulta eliminada" });
    }

    private static void EliminarArchivoFisico(string nombreAlmacenado, int mascotaId)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory, "uploads", mascotaId.ToString(), nombreAlmacenado);
        if (System.IO.File.Exists(path))
            System.IO.File.Delete(path);
    }
}
