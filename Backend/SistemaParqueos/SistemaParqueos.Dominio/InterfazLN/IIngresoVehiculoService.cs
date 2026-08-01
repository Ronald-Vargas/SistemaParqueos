using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN;

public interface IIngresoVehiculoService
{
    Task<Respuesta<IEnumerable<IngresoResponseDto>>> ObtenerTodosAsync();
    Task<Respuesta<IngresoResponseDto>> ObtenerPorIdAsync(int id);
    Task<Respuesta<IngresoResponseDto>> RegistrarIngresoAsync(IngresoRegistrarDto dto);
    Task<Respuesta<FacturaResponseDto>> RegistrarSalidaAsync(int ingresoId);
}
