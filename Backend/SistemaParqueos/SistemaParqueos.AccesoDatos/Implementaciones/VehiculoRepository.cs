using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;

namespace SistemaParqueos.AccesoDatos.Implementaciones;

public class VehiculoRepository : RepositorioBase<Vehiculo, int>, IVehiculoRepository
{
    public VehiculoRepository(ParqueosDbContext contexto) : base(contexto)
    {
    }

    public override async Task<IEnumerable<Vehiculo>> ObtenerTodosAsync()
    {
        return await DbSet.AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.TipoVehiculo)
            .ToListAsync();
    }

    public override async Task<Vehiculo?> ObtenerPorIdAsync(int id)
    {
        return await DbSet
            .Include(v => v.Cliente)
            .Include(v => v.TipoVehiculo)
            .FirstOrDefaultAsync(v => v.VehiculoId == id);
    }

    public async Task<bool> ExistePlacaAsync(string placa, int? excluirId = null)
    {
        return await DbSet.AnyAsync(v => v.Placa == placa && (excluirId == null || v.VehiculoId != excluirId));
    }

    public async Task<Vehiculo?> ObtenerPorPlacaAsync(string placa)
    {
        return await DbSet
            .Include(v => v.Cliente)
            .Include(v => v.TipoVehiculo)
            .FirstOrDefaultAsync(v => v.Placa == placa);
    }

    public override async Task EliminarAsync(int id)
    {
        var vehiculo = await DbSet.FindAsync(id);
        if (vehiculo is not null)
        {
            vehiculo.Activo = false;
            vehiculo.ActualizadoEn = DateTime.UtcNow;
            await Contexto.SaveChangesAsync();
        }
    }
}
