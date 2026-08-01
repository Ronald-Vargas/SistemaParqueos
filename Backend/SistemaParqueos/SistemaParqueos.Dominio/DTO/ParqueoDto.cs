using System.ComponentModel.DataAnnotations;

namespace SistemaParqueos.Dominio.DTO;

public class ParqueoRequestDto
{
    [Required, MaxLength(150)]
    public string NombreParqueo { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string Direccion { get; set; } = string.Empty;

    [MaxLength(25)]
    public string? Telefono { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La capacidad total debe ser mayor a cero.")]
    public int CapacidadTotal { get; set; }
}

public class ParqueoResponseDto
{
    public int ParqueoId { get; set; }
    public string NombreParqueo { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public int CapacidadTotal { get; set; }
    public bool Activo { get; set; }
    public int EspaciosTotales { get; set; }
    public int EspaciosDisponibles { get; set; }
}
