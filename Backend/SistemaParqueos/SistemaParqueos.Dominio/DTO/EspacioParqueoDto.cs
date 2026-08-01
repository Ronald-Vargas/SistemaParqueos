using System.ComponentModel.DataAnnotations;

namespace SistemaParqueos.Dominio.DTO;

public class EspacioParqueoRequestDto
{
    [Required]
    public int ParqueoId { get; set; }

    [Required, MaxLength(20)]
    public string NumeroEspacio { get; set; } = string.Empty;
}

public class EspacioParqueoResponseDto
{
    public int EspacioId { get; set; }
    public int ParqueoId { get; set; }
    public string? NombreParqueo { get; set; }
    public string NumeroEspacio { get; set; } = string.Empty;
    public bool Disponible { get; set; }
    public bool Activo { get; set; }
}
