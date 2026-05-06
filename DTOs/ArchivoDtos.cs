namespace VetManagerAPI.DTOs;

public record ArchivoDto(
    int      Id,
    string   NombreOriginal,
    string   ContentType,
    long     TamanioBytes,
    string?  Descripcion,
    DateTime FechaSubida,
    string   Subido,
    int?     ConsultaId
);
