using System.ComponentModel.DataAnnotations;

namespace SistemaParqueos.Dominio.DTO;

public class TarifaRequestDto
{
    [Required]
    public int TipoVehiculoId { get; set; }

    [Required, MaxLength(100)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "El monto por hora debe ser mayor a cero.")]
    public decimal MontoHora { get; set; }
}

public class TarifaResponseDto
{
    public int TarifaId { get; set; }
    public int TipoVehiculoId { get; set; }
    public string? TipoVehiculoDescripcion { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal MontoHora { get; set; }
    public bool Activo { get; set; }
}
