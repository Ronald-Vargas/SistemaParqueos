namespace SistemaParqueos.Dominio.InterfacesAD;

public interface IRepositorioBase<TEntity, in TKey> where TEntity : class
{
    Task<IEnumerable<TEntity>> ObtenerTodosAsync();
    Task<TEntity?> ObtenerPorIdAsync(TKey id);
    Task<TEntity> CrearAsync(TEntity entidad);
    Task ActualizarAsync(TEntity entidad);
    Task EliminarAsync(TKey id);
    Task<bool> ExisteAsync(TKey id);
}
