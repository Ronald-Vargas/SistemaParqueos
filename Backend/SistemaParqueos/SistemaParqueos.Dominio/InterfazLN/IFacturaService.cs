using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN;

public interface IFacturaService
{
    Task<Respuesta<IEnumerable<FacturaResponseDto>>> ObtenerTodosAsync();
    Task<Respuesta<FacturaResponseDto>> ObtenerPorIdAsync(int id);
    Task<Respuesta<FacturaResponseDto>> ActualizarAsync(int id, FacturaRequestDto dto);
    Task<Respuesta<bool>> EliminarAsync(int id);
}
