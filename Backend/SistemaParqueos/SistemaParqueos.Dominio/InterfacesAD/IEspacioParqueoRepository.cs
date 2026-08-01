using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.Dominio.InterfacesAD;

public interface IEspacioParqueoRepository : IRepositorioBase<EspacioParqueo, int>
{
    Task<bool> ExisteNumeroEnParqueoAsync(int parqueoId, string numeroEspacio, int? excluirId = null);
    Task<EspacioParqueo?> ObtenerDisponibleAsync(int parqueoId);
    Task<IEnumerable<EspacioParqueo>> ObtenerPorParqueoAsync(int parqueoId);
    Task<int> ContarDisponiblesAsync();
}
