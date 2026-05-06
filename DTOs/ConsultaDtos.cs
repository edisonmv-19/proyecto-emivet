using System.ComponentModel.DataAnnotations;

namespace VetManagerAPI.DTOs;

public record CreateConsultaDto(
    [Required, MaxLength(500)] string  MotivoConsulta,
    string?   EnfermedadActual,
    string?   Alimentacion,
    string?   Vacunacion,
    string?   Desparasitacion,
    string?   AntecedentesPatologicos,
    string?   AntecedentesCirugias,
    decimal?  Temperatura,
    int?      FrecuenciaCardiaca,
    int?      FrecuenciaRespiratoria,
    decimal?  PesoConsulta,
    string?   TiempoLlenadoCapilar,
    string?   ColorMucosas,
    string?   EstadoHidratacion,
    [Range(1, 9)] int? CondicionCorporal,
    string?   ExamenFisicoObservaciones,
    string?   DiagnosticoPresuntivo,
    string?   DiagnosticoDefinitivo,
    string?   Tratamiento,
    string?   Medicamentos,
    string?   Observaciones,
    DateTime? ProximaCita,
    DateTime? FechaConsulta,
    string TipoConsulta = "consulta"
);

public record ConsultaResumenDto(
    int      Id,
    DateTime FechaConsulta,
    string   MotivoConsulta,
    string?  DiagnosticoDefinitivo,
    string?  DiagnosticoPresuntivo,
    string   Veterinario,
    int      TotalArchivos,
    string   TipoConsulta
);

public record ConsultaDetalleDto(
    int      Id,
    int      MascotaId,
    string   NombreMascota,
    string   Veterinario,
    DateTime FechaConsulta,
    // Anamnesis
    string   MotivoConsulta,
    string?  EnfermedadActual,
    string?  Alimentacion,
    string?  Vacunacion,
    string?  Desparasitacion,
    string?  AntecedentesPatologicos,
    string?  AntecedentesCirugias,
    // Examen físico
    decimal? Temperatura,
    int?     FrecuenciaCardiaca,
    int?     FrecuenciaRespiratoria,
    decimal? PesoConsulta,
    string?  TiempoLlenadoCapilar,
    string?  ColorMucosas,
    string?  EstadoHidratacion,
    int?     CondicionCorporal,
    string?  ExamenFisicoObservaciones,
    // Diagnóstico
    string?  DiagnosticoPresuntivo,
    string?  DiagnosticoDefinitivo,
    string?  Tratamiento,
    string?  Medicamentos,
    string?  Observaciones,
    DateTime? ProximaCita,
    DateTime CreadoEn,
    string   TipoConsulta,
    List<ArchivoDto> Archivos
);
