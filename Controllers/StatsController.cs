using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetManagerAPI.Data;

namespace VetManagerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StatsController(VetDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var totalPropietarios = await db.Propietarios.CountAsync();
        var totalMascotas     = await db.Mascotas.CountAsync();
        var ciudades          = await db.Propietarios
            .Select(p => p.Ciudad.ToLower().Trim())
            .Distinct()
            .CountAsync();

        return Ok(new
        {
            total_propietarios = totalPropietarios,
            total_mascotas     = totalMascotas,
            ciudades
        });
    }
}
