using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.Dominio.InterfacesAD;

public interface ITarifaRepository : IRepositorioBase<Tarifa, int>
{
    Task<Tarifa?> ObtenerActivaPorTipoVehiculoAsync(int tipoVehiculoId);
}
