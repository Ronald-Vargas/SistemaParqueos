namespace SistemaParqueos.Dominio.Entidades;

public class Parqueo : AuditableEntity
{
    public int ParqueoId { get; set; }
    public string NombreParqueo { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public int CapacidadTotal { get; set; }

    public ICollection<EspacioParqueo> EspaciosParqueo { get; set; } = new List<EspacioParqueo>();
}
