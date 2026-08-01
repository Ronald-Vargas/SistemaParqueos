using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.Dominio.InterfacesAD;

public interface ITipoVehiculoRepository : IRepositorioBase<TipoVehiculo, int>
{
    Task<bool> ExisteDescripcionAsync(string descripcion, int? excluirId = null);
}
