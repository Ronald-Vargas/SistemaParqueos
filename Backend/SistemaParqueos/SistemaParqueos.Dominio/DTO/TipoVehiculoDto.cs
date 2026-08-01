using System.ComponentModel.DataAnnotations;

namespace SistemaParqueos.Dominio.DTO;

public class TipoVehiculoRequestDto
{
    [Required, MaxLength(100)]
    public string Descripcion { get; set; } = string.Empty;
}

public class TipoVehiculoResponseDto
{
    public int TipoVehiculoId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
