namespace SistemaParqueos.Dominio.Entidades;

public class Vehiculo : AuditableEntity
{
    public int VehiculoId { get; set; }
    public int ClienteId { get; set; }
    public int TipoVehiculoId { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string? Modelo { get; set; }
    public string? Color { get; set; }

    public Cliente? Cliente { get; set; }
    public TipoVehiculo? TipoVehiculo { get; set; }
    public ICollection<IngresoVehiculo> IngresosVehiculo { get; set; } = new List<IngresoVehiculo>();
}
