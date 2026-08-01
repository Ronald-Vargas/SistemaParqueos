using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;

namespace SistemaParqueos.AccesoDatos.Implementaciones;

public class FacturaRepository : RepositorioBase<Factura, int>, IFacturaRepository
{
    public FacturaRepository(ParqueosDbContext contexto) : base(contexto)
    {
    }

    private IQueryable<Factura> ConIncludes()
    {
        return DbSet
            .Include(f => f.IngresoVehiculo)
                .ThenInclude(i => i!.Vehiculo)
                    .ThenInclude(v => v!.Cliente);
    }

    public override async Task<IEnumerable<Factura>> ObtenerTodosAsync()
    {
        return await ConIncludes().AsNoTracking().OrderByDescending(f => f.FechaFactura).ToListAsync();
    }

    public override async Task<Factura?> ObtenerPorIdAsync(int id)
    {
        return await ConIncludes().FirstOrDefaultAsync(f => f.FacturaId == id);
    }

    public async Task<decimal> ObtenerFacturacionDiariaAsync(DateTime fecha)
    {
        var inicio = fecha.Date;
        var fin = inicio.AddDays(1);
        return await DbSet
            .Where(f => f.FechaFactura >= inicio && f.FechaFactura < fin)
            .SumAsync(f => (decimal?)f.MontoTotal) ?? 0m;
    }

    public async Task<decimal> ObtenerFacturacionMensualAsync(int anio, int mes)
    {
        var inicio = new DateTime(anio, mes, 1, 0, 0, 0, DateTimeKind.Utc);
        var fin = inicio.AddMonths(1);
        return await DbSet
            .Where(f => f.FechaFactura >= inicio && f.FechaFactura < fin)
            .SumAsync(f => (decimal?)f.MontoTotal) ?? 0m;
    }
}
