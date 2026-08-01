using System.ComponentModel.DataAnnotations;

namespace SistemaParqueos.Dominio.DTO;

public class VehiculoRequestDto
{
    [Required]
    public int ClienteId { get; set; }

    [Required]
    public int TipoVehiculoId { get; set; }

    [Required, MaxLength(20)]
    public string Placa { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Marca { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Modelo { get; set; }

    [MaxLength(50)]
    public string? Color { get; set; }
}

public class VehiculoResponseDto
{
    public int VehiculoId { get; set; }
    public int ClienteId { get; set; }
    public string? ClienteNombre { get; set; }
    public int TipoVehiculoId { get; set; }
    public string? TipoVehiculoDescripcion { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string? Modelo { get; set; }
    public string? Color { get; set; }
    public bool Activo { get; set; }
}
