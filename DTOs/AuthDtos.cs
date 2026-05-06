using System.ComponentModel.DataAnnotations;

namespace VetManagerAPI.DTOs;

public record LoginDto(
    [Required] string Username,
    [Required] string Password
);

public record LoginResponseDto(
    string Token,
    DateTime Expira,
    string Username,
    string Rol
);
