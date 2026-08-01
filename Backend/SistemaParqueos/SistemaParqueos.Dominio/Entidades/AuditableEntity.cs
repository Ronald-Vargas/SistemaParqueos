namespace SistemaParqueos.Dominio.Entidades;

public abstract class AuditableEntity
{
    public bool Activo { get; set; } = true;
    public DateTime CreadoEn { get; set; }
    public string? CreadoPor { get; set; }
    public DateTime? ActualizadoEn { get; set; }
    public string? ActualizadoPor { get; set; }
    public byte[] RowVer { get; set; } = null!;
}
