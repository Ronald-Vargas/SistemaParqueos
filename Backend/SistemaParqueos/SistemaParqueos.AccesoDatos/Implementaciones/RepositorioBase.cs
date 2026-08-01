using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.Dominio.InterfacesAD;

namespace SistemaParqueos.AccesoDatos.Implementaciones;

public abstract class RepositorioBase<TEntity, TKey> : IRepositorioBase<TEntity, TKey> where TEntity : class
{
    protected readonly ParqueosDbContext Contexto;
    protected readonly DbSet<TEntity> DbSet;

    protected RepositorioBase(ParqueosDbContext contexto)
    {
        Contexto = contexto;
        DbSet = contexto.Set<TEntity>();
    }

    public virtual async Task<IEnumerable<TEntity>> ObtenerTodosAsync()
    {
        return await DbSet.AsNoTracking().ToListAsync();
    }

    public virtual async Task<TEntity?> ObtenerPorIdAsync(TKey id)
    {
        return await DbSet.FindAsync(id);
    }

    public virtual async Task<TEntity> CrearAsync(TEntity entidad)
    {
        DbSet.Add(entidad);
        await Contexto.SaveChangesAsync();
        return entidad;
    }

    public virtual async Task ActualizarAsync(TEntity entidad)
    {
        DbSet.Update(entidad);
        await Contexto.SaveChangesAsync();
    }

    public virtual async Task EliminarAsync(TKey id)
    {
        var entidad = await DbSet.FindAsync(id);
        if (entidad is not null)
        {
            DbSet.Remove(entidad);
            await Contexto.SaveChangesAsync();
        }
    }

    public virtual async Task<bool> ExisteAsync(TKey id)
    {
        var entidad = await DbSet.FindAsync(id);
        return entidad is not null;
    }
}
