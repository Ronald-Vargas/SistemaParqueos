using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.Dominio.InterfacesAD;

public interface IIngresoVehiculoRepository : IRepositorioBase<IngresoVehiculo, int>
{
    Task<IngresoVehiculo?> ObtenerIngresoActivoPorVehiculoAsync(int vehiculoId);
    Task<int> ContarIngresadosHoyAsync();
}
