using System.ComponentModel.DataAnnotations;

namespace VetManagerAPI.Models;

public class ConsultaClinica
{
    public int Id { get; set; }

    public int MascotaId { get; set; }
    public Mascota Mascota { get; set; } = null!;

    public int UsuarioId { get; set; }
    public Usuario Veterinario { get; set; } = null!;

    public DateTime FechaConsulta { get; set; } = DateTime.UtcNow;

    // ── Anamnesis ──────────────────────────────────────────────────────────────
    [Required, MaxLength(500)]
    public string MotivoConsulta { get; set; } = string.Empty;

    [MaxLength(2000)] public string? EnfermedadActual       { get; set; }
    [MaxLength(100)]  public string? Alimentacion           { get; set; }
    [MaxLength(500)]  public string? Vacunacion             { get; set; }
    [MaxLength(500)]  public string? Desparasitacion        { get; set; }
    [MaxLength(1000)] public string? AntecedentesPatologicos { get; set; }
    [MaxLength(1000)] public string? AntecedentesCirugias   { get; set; }

    // ── Examen físico ──────────────────────────────────────────────────────────
    public decimal? Temperatura          { get; set; }  // °C
    public int?     FrecuenciaCardiaca   { get; set; }  // lpm
    public int?     FrecuenciaRespiratoria { get; set; } // rpm
    public decimal? PesoConsulta         { get; set; }  // kg (puede diferir del registro)
    [MaxLength(50)]  public string? TiempoLlenadoCapilar { get; set; }
    [MaxLength(50)]  public string? ColorMucosas         { get; set; }
    [MaxLength(50)]  public string? EstadoHidratacion    { get; set; }
    public int?     CondicionCorporal    { get; set; }  // escala 1-9
    [MaxLength(2000)] public string? ExamenFisicoObservaciones { get; set; }

    // ── Diagnóstico y tratamiento ──────────────────────────────────────────────
    [MaxLength(1000)] public string? DiagnosticoPresuntivo  { get; set; }
    [MaxLength(1000)] public string? DiagnosticoDefinitivo  { get; set; }
    [MaxLength(2000)] public string? Tratamiento            { get; set; }
    [MaxLength(2000)] public string? Medicamentos           { get; set; }
    [MaxLength(2000)] public string? Observaciones          { get; set; }
    public DateTime? ProximaCita { get; set; }

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    [MaxLength(20)] public string TipoConsulta { get; set; } = "consulta"; // "consulta" | "seguimiento"

    public List<ArchivoMascota> Archivos { get; set; } = [];
}
