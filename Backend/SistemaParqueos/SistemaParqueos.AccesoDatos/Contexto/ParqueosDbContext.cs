using Microsoft.EntityFrameworkCore;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Contexto;

public class ParqueosDbContext : DbContext
{
    public ParqueosDbContext(DbContextOptions<ParqueosDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<TipoVehiculo> TiposVehiculo => Set<TipoVehiculo>();
    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    public DbSet<Parqueo> Parqueos => Set<Parqueo>();
    public DbSet<EspacioParqueo> EspaciosParqueo => Set<EspacioParqueo>();
    public DbSet<Tarifa> Tarifas => Set<Tarifa>();
    public DbSet<IngresoVehiculo> IngresosVehiculo => Set<IngresoVehiculo>();
    public DbSet<Factura> Facturas => Set<Factura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entidad =>
        {
            entidad.ToTable("Cliente");
            entidad.HasKey(c => c.ClienteId);
            entidad.HasIndex(c => c.Cedula).IsUnique().HasDatabaseName("UQ_Cliente_Cedula");
            entidad.Property(c => c.RowVer).IsRowVersion();
        });

        modelBuilder.Entity<TipoVehiculo>(entidad =>
        {
            entidad.ToTable("TipoVehiculo");
            entidad.HasKey(t => t.TipoVehiculoId);
            entidad.HasIndex(t => t.Descripcion).IsUnique().HasDatabaseName("UQ_TipoVehiculo");
            entidad.Property(t => t.RowVer).IsRowVersion();
        });

        modelBuilder.Entity<Vehiculo>(entidad =>
        {
            entidad.ToTable("Vehiculo");
            entidad.HasKey(v => v.VehiculoId);
            entidad.HasIndex(v => v.Placa).IsUnique().HasDatabaseName("UQ_Vehiculo_Placa");
            entidad.Property(v => v.RowVer).IsRowVersion();

            entidad.HasOne(v => v.Cliente)
                .WithMany(c => c.Vehiculos)
                .HasForeignKey(v => v.ClienteId)
                .HasConstraintName("FK_Vehiculo_Cliente")
                .OnDelete(DeleteBehavior.Restrict);

            entidad.HasOne(v => v.TipoVehiculo)
                .WithMany(t => t.Vehiculos)
                .HasForeignKey(v => v.TipoVehiculoId)
                .HasConstraintName("FK_Vehiculo_TipoVehiculo")
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Parqueo>(entidad =>
        {
            entidad.ToTable("Parqueo", t => t.HasCheckConstraint("CK_Parqueo_Capacidad", "[CapacidadTotal] > 0"));
            entidad.HasKey(p => p.ParqueoId);
            entidad.Property(p => p.RowVer).IsRowVersion();
        });

        modelBuilder.Entity<EspacioParqueo>(entidad =>
        {
            entidad.ToTable("EspacioParqueo");
            entidad.HasKey(e => e.EspacioId);
            entidad.HasIndex(e => new { e.ParqueoId, e.NumeroEspacio }).IsUnique().HasDatabaseName("UQ_Espacio");
            entidad.Property(e => e.RowVer).IsRowVersion();

            entidad.HasOne(e => e.Parqueo)
                .WithMany(p => p.EspaciosParqueo)
                .HasForeignKey(e => e.ParqueoId)
                .HasConstraintName("FK_Espacio_Parqueo")
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tarifa>(entidad =>
        {
            entidad.ToTable("Tarifa", t => t.HasCheckConstraint("CK_Tarifa_Monto", "[MontoHora] > 0"));
            entidad.HasKey(t => t.TarifaId);
            entidad.Property(t => t.MontoHora).HasColumnType("decimal(18,2)");
            entidad.Property(t => t.RowVer).IsRowVersion();

            entidad.HasOne(t => t.TipoVehiculo)
                .WithMany(tv => tv.Tarifas)
                .HasForeignKey(t => t.TipoVehiculoId)
                .HasConstraintName("FK_Tarifa_TipoVehiculo")
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<IngresoVehiculo>(entidad =>
        {
            entidad.ToTable("IngresoVehiculo");
            entidad.HasKey(i => i.IngresoId);
            entidad.Property(i => i.Estado).HasMaxLength(20);
            entidad.Property(i => i.RowVer).IsRowVersion();

            entidad.HasOne(i => i.Vehiculo)
                .WithMany(v => v.IngresosVehiculo)
                .HasForeignKey(i => i.VehiculoId)
                .HasConstraintName("FK_Ingreso_Vehiculo")
                .OnDelete(DeleteBehavior.Restrict);

            entidad.HasOne(i => i.EspacioParqueo)
                .WithMany(e => e.IngresosVehiculo)
                .HasForeignKey(i => i.EspacioId)
                .HasConstraintName("FK_Ingreso_Espacio")
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Factura>(entidad =>
        {
            entidad.ToTable("Factura", t => t.HasCheckConstraint("CK_Factura_Monto", "[MontoTotal] >= 0"));
            entidad.HasKey(f => f.FacturaId);
            entidad.Property(f => f.HorasCobradas).HasColumnType("decimal(10,2)");
            entidad.Property(f => f.MontoTotal).HasColumnType("decimal(18,2)");
            entidad.Property(f => f.RowVer).IsRowVersion();

            entidad.HasOne(f => f.IngresoVehiculo)
                .WithMany(i => i.Facturas)
                .HasForeignKey(f => f.IngresoId)
                .HasConstraintName("FK_Factura_Ingreso")
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
