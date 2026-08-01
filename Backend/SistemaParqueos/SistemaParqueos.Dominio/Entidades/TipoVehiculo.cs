namespace SistemaParqueos.Dominio.Entidades;

public class TipoVehiculo : AuditableEntity
{
    public int TipoVehiculoId { get; set; }
    public string Descripcion { get; set; } = string.Empty;

    public ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
    public ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();
}
