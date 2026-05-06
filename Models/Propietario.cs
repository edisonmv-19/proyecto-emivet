using System.ComponentModel.DataAnnotations;

namespace VetManagerAPI.Models;

public class Propietario
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Cedula { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Ciudad { get; set; } = string.Empty;

    [Range(1, 120)]
    public int Edad { get; set; }

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public List<Mascota> Mascotas { get; set; } = [];
}
