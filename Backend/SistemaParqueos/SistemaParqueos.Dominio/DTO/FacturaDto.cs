using System.ComponentModel.DataAnnotations;

namespace SistemaParqueos.Dominio.DTO;

public class FacturaRequestDto
{
    [Required]
    public int IngresoId { get; set; }

    [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Las horas cobradas deben ser mayores a cero.")]
    public decimal HorasCobradas { get; set; }

    [Range(0, (double)decimal.MaxValue, ErrorMessage = "El monto total no puede ser negativo.")]
    public decimal MontoTotal { get; set; }
}

public class FacturaResponseDto
{
    public int FacturaId { get; set; }
    public int IngresoId { get; set; }
    public string? Placa { get; set; }
    public string? ClienteNombre { get; set; }
    public DateTime FechaFactura { get; set; }
    public decimal HorasCobradas { get; set; }
    public decimal MontoTotal { get; set; }
}
