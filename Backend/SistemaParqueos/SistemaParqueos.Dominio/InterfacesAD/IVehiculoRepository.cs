using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.Dominio.InterfacesAD;

public interface IVehiculoRepository : IRepositorioBase<Vehiculo, int>
{
    Task<bool> ExistePlacaAsync(string placa, int? excluirId = null);
    Task<Vehiculo?> ObtenerPorPlacaAsync(string placa);
}
