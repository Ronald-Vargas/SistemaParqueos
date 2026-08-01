using System.ComponentModel.DataAnnotations;

namespace SistemaParqueos.Dominio.DTO;

public class ClienteRequestDto
{
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Apellidos { get; set; } = string.Empty;

    [Required, MaxLength(25)]
    public string Cedula { get; set; } = string.Empty;

    [MaxLength(25)]
    public string? Telefono { get; set; }

    [EmailAddress, MaxLength(254)]
    public string? Correo { get; set; }
}

public class ClienteResponseDto
{
    public int ClienteId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public bool Activo { get; set; }
    public DateTime CreadoEn { get; set; }
}
