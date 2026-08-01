namespace SistemaParqueos.Dominio.Entidades;

public class EspacioParqueo : AuditableEntity
{
    public int EspacioId { get; set; }
    public int ParqueoId { get; set; }
    public string NumeroEspacio { get; set; } = string.Empty;
    public bool Disponible { get; set; } = true;

    public Parqueo? Parqueo { get; set; }
    public ICollection<IngresoVehiculo> IngresosVehiculo { get; set; } = new List<IngresoVehiculo>();
}
