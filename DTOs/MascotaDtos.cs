using System.ComponentModel.DataAnnotations;

namespace VetManagerAPI.DTOs;

public record CreateMascotaDto(
    [Required, MaxLength(100)] string Nombre,
    [Required, MaxLength(50)]  string Especie,
    [Required, MaxLength(30)]  string Sexo,
    [Required, MaxLength(100)] string Raza,
    [Range(0, 50)]             int    Edad,
    [Range(0, 500)]            int    PesoKg
);

public record UpdateMascotaDto(
    [MaxLength(100)] string? Nombre,
    [MaxLength(50)]  string? Especie,
    [MaxLength(30)]  string? Sexo,
    [MaxLength(100)] string? Raza,
    [Range(0, 50)]   int?    Edad,
    [Range(0, 500)]  int?    PesoKg
);

public record MascotaDto(
    int Id,
    string Nombre,
    int Edad,
    int EdadMeses,
    string Especie,
    string Sexo,
    string Raza,
    int PesoKg,
    int PesoGr,
    DateTime CreadoEn
);
