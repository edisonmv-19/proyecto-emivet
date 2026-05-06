using System.ComponentModel.DataAnnotations;

namespace VetManagerAPI.DTOs;

public record CreatePropietarioDto(
    [Required, MaxLength(200)] string Nombre,
    [Required, MaxLength(30)]  string Cedula,
    [Required, MaxLength(100)] string Ciudad,
    [Range(1, 120)]            int Edad,
    List<CreateMascotaDto>?    Mascotas
);

public record UpdatePropietarioDto(
    [MaxLength(200)] string? Nombre,
    [MaxLength(100)] string? Ciudad,
    [Range(1, 120)]  int?    Edad
);

public record PropietarioDto(
    int Id,
    string Nombre,
    string Cedula,
    string Ciudad,
    int Edad,
    DateTime CreadoEn,
    List<MascotaDto> Mascotas
);
