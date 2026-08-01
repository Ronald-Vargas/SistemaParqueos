using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;

namespace SistemaParqueos.AccesoDatos.Implementaciones;

public class IngresoVehiculoRepository : RepositorioBase<IngresoVehiculo, int>, IIngresoVehiculoRepository
{
    public IngresoVehiculoRepository(ParqueosDbContext contexto) : base(contexto)
    {
    }

    private IQueryable<IngresoVehiculo> ConIncludes()
    {
        return DbSet
            .Include(i => i.Vehiculo)
            .Include(i => i.EspacioParqueo)
                .ThenInclude(e => e!.Parqueo);
    }

    public override async Task<IEnumerable<IngresoVehiculo>> ObtenerTodosAsync()
    {
        return await ConIncludes().AsNoTracking().OrderByDescending(i => i.FechaIngreso).ToListAsync();
    }

    public override async Task<IngresoVehiculo?> ObtenerPorIdAsync(int id)
    {
        return await ConIncludes().FirstOrDefaultAsync(i => i.IngresoId == id);
    }

    public async Task<IngresoVehiculo?> ObtenerIngresoActivoPorVehiculoAsync(int vehiculoId)
    {
        return await DbSet.FirstOrDefaultAsync(i => i.VehiculoId == vehiculoId && i.Estado == EstadoIngreso.Activo);
    }

    public async Task<int> ContarIngresadosHoyAsync()
    {
        var hoy = DateTime.UtcNow.Date;
        return await DbSet.CountAsync(i => i.FechaIngreso >= hoy && i.FechaIngreso < hoy.AddDays(1));
    }
}
