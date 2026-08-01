namespace SistemaParqueos.Dominio.Entidades;

public static class EstadoIngreso
{
    public const string Activo = "Activo";
    public const string Finalizado = "Finalizado";
}

public class IngresoVehiculo
{
    public int IngresoId { get; set; }
    public int VehiculoId { get; set; }
    public int EspacioId { get; set; }
    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaSalida { get; set; }
    public string Estado { get; set; } = EstadoIngreso.Activo;
    public DateTime CreadoEn { get; set; }
    public string? CreadoPor { get; set; }
    public DateTime? ActualizadoEn { get; set; }
    public string? ActualizadoPor { get; set; }
    public byte[] RowVer { get; set; } = null!;

    public Vehiculo? Vehiculo { get; set; }
    public EspacioParqueo? EspacioParqueo { get; set; }
    public ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
