using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;

namespace SistemaParqueos.AccesoDatos.Implementaciones;

public class ParqueoRepository : RepositorioBase<Parqueo, int>, IParqueoRepository
{
    public ParqueoRepository(ParqueosDbContext contexto) : base(contexto)
    {
    }

    public override async Task<IEnumerable<Parqueo>> ObtenerTodosAsync()
    {
        return await DbSet.AsNoTracking().Include(p => p.EspaciosParqueo).ToListAsync();
    }

    public override async Task<Parqueo?> ObtenerPorIdAsync(int id)
    {
        return await DbSet.Include(p => p.EspaciosParqueo).FirstOrDefaultAsync(p => p.ParqueoId == id);
    }

    public override async Task EliminarAsync(int id)
    {
        var parqueo = await DbSet.FindAsync(id);
        if (parqueo is not null)
        {
            parqueo.Activo = false;
            parqueo.ActualizadoEn = DateTime.UtcNow;
            await Contexto.SaveChangesAsync();
        }
    }
}
