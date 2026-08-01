namespace SistemaParqueos.Dominio.Entidades;

public class Tarifa : AuditableEntity
{
    public int TarifaId { get; set; }
    public int TipoVehiculoId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal MontoHora { get; set; }

    public TipoVehiculo? TipoVehiculo { get; set; }
}
