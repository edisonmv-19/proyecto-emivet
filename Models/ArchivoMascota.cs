using System.ComponentModel.DataAnnotations;

namespace VetManagerAPI.Models;

public class ArchivoMascota
{
    public int Id { get; set; }

    public int MascotaId { get; set; }
    public Mascota Mascota { get; set; } = null!;

    public int? ConsultaId { get; set; }
    public ConsultaClinica? Consulta { get; set; }

    [Required, MaxLength(300)]
    public string NombreOriginal    { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string NombreAlmacenado  { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ContentType       { get; set; } = string.Empty;

    public long    TamanioBytes     { get; set; }

    [MaxLength(500)]
    public string? Descripcion      { get; set; }

    public DateTime FechaSubida     { get; set; } = DateTime.UtcNow;

    public int     UsuarioId        { get; set; }
    public Usuario Usuario          { get; set; } = null!;
}
