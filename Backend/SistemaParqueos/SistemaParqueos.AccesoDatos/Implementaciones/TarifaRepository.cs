using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;

namespace SistemaParqueos.AccesoDatos.Implementaciones;

public class TarifaRepository : RepositorioBase<Tarifa, int>, ITarifaRepository
{
    public TarifaRepository(ParqueosDbContext contexto) : base(contexto)
    {
    }

    public override async Task<IEnumerable<Tarifa>> ObtenerTodosAsync()
    {
        return await DbSet.AsNoTracking().Include(t => t.TipoVehiculo).ToListAsync();
    }

    public override async Task<Tarifa?> ObtenerPorIdAsync(int id)
    {
        return await DbSet.Include(t => t.TipoVehiculo).FirstOrDefaultAsync(t => t.TarifaId == id);
    }

    public async Task<Tarifa?> ObtenerActivaPorTipoVehiculoAsync(int tipoVehiculoId)
    {
        return await DbSet.FirstOrDefaultAsync(t => t.TipoVehiculoId == tipoVehiculoId && t.Activo);
    }

    public override async Task EliminarAsync(int id)
    {
        var tarifa = await DbSet.FindAsync(id);
        if (tarifa is not null)
        {
            tarifa.Activo = false;
            tarifa.ActualizadoEn = DateTime.UtcNow;
            await Contexto.SaveChangesAsync();
        }
    }
}
