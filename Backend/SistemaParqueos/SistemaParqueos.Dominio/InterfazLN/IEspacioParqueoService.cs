using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN;

public interface IEspacioParqueoService
{
    Task<Respuesta<IEnumerable<EspacioParqueoResponseDto>>> ObtenerTodosAsync();
    Task<Respuesta<EspacioParqueoResponseDto>> ObtenerPorIdAsync(int id);
    Task<Respuesta<EspacioParqueoResponseDto>> CrearAsync(EspacioParqueoRequestDto dto);
    Task<Respuesta<EspacioParqueoResponseDto>> ActualizarAsync(int id, EspacioParqueoRequestDto dto);
    Task<Respuesta<bool>> EliminarAsync(int id);
}
