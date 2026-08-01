using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;

namespace SistemaParqueos.AccesoDatos.Implementaciones;

public class EspacioParqueoRepository : RepositorioBase<EspacioParqueo, int>, IEspacioParqueoRepository
{
    public EspacioParqueoRepository(ParqueosDbContext contexto) : base(contexto)
    {
    }

    public override async Task<IEnumerable<EspacioParqueo>> ObtenerTodosAsync()
    {
        return await DbSet.AsNoTracking().Include(e => e.Parqueo).ToListAsync();
    }

    public override async Task<EspacioParqueo?> ObtenerPorIdAsync(int id)
    {
        return await DbSet.Include(e => e.Parqueo).FirstOrDefaultAsync(e => e.EspacioId == id);
    }

    public async Task<bool> ExisteNumeroEnParqueoAsync(int parqueoId, string numeroEspacio, int? excluirId = null)
    {
        return await DbSet.AnyAsync(e =>
            e.ParqueoId == parqueoId &&
            e.NumeroEspacio == numeroEspacio &&
            (excluirId == null || e.EspacioId != excluirId));
    }

    public async Task<EspacioParqueo?> ObtenerDisponibleAsync(int parqueoId)
    {
        return await DbSet.FirstOrDefaultAsync(e =>
            e.ParqueoId == parqueoId && e.Disponible && e.Activo);
    }

    public async Task<IEnumerable<EspacioParqueo>> ObtenerPorParqueoAsync(int parqueoId)
    {
        return await DbSet.AsNoTracking().Where(e => e.ParqueoId == parqueoId).ToListAsync();
    }

    public async Task<int> ContarDisponiblesAsync()
    {
        return await DbSet.CountAsync(e => e.Disponible && e.Activo);
    }

    public override async Task EliminarAsync(int id)
    {
        var espacio = await DbSet.FindAsync(id);
        if (espacio is not null)
        {
            espacio.Activo = false;
            espacio.ActualizadoEn = DateTime.UtcNow;
            await Contexto.SaveChangesAsync();
        }
    }
}
