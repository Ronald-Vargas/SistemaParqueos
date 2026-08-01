using System.ComponentModel.DataAnnotations;

namespace SistemaParqueos.Dominio.DTO;

public class IngresoRegistrarDto
{
    [Required]
    public int VehiculoId { get; set; }

    [Required]
    public int ParqueoId { get; set; }
}

public class IngresoResponseDto
{
    public int IngresoId { get; set; }
    public int VehiculoId { get; set; }
    public string? Placa { get; set; }
    public int EspacioId { get; set; }
    public string? NumeroEspacio { get; set; }
    public int ParqueoId { get; set; }
    public string? NombreParqueo { get; set; }
    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaSalida { get; set; }
    public string Estado { get; set; } = string.Empty;
}
