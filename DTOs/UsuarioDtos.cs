using System.ComponentModel.DataAnnotations;

namespace VetManagerAPI.DTOs;

public record CreateUsuarioDto(
    [Required, MaxLength(100)]  string Username,
    [Required, MinLength(8)]    string Password,
    [MaxLength(20)]             string Rol = "veterinario"
);

public record CambiarPasswordDto(
    [Required] string PasswordActual,
    [Required, MinLength(8)] string NuevoPassword
);

public record UsuarioDto(
    int Id,
    string Username,
    string Rol,
    bool Activo,
    DateTime CreadoEn
);
