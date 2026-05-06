using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetManagerAPI.Models;

public class Mascota
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(0, 50)]
    public int Edad { get; set; }

    [Required, MaxLength(50)]
    public string Especie { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Sexo { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Raza { get; set; } = string.Empty;

    [Range(0, 500)]
    public int PesoKg { get; set; }

    [NotMapped]
    public int EdadMeses => Edad * 12;

    [NotMapped]
    public int PesoGr => PesoKg * 1000;

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public int PropietarioId { get; set; }
    public Propietario Propietario { get; set; } = null!;

    public List<ConsultaClinica> Consultas { get; set; } = [];
    public List<ArchivoMascota>  Archivos  { get; set; } = [];
}
