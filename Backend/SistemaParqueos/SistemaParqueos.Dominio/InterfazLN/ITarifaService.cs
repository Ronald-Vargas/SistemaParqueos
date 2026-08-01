using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN;

public interface ITarifaService
{
    Task<Respuesta<IEnumerable<TarifaResponseDto>>> ObtenerTodosAsync();
    Task<Respuesta<TarifaResponseDto>> ObtenerPorIdAsync(int id);
    Task<Respuesta<TarifaResponseDto>> CrearAsync(TarifaRequestDto dto);
    Task<Respuesta<TarifaResponseDto>> ActualizarAsync(int id, TarifaRequestDto dto);
    Task<Respuesta<bool>> EliminarAsync(int id);
}
