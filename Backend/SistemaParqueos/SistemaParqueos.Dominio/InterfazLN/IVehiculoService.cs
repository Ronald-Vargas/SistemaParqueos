using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN;

public interface IVehiculoService
{
    Task<Respuesta<IEnumerable<VehiculoResponseDto>>> ObtenerTodosAsync();
    Task<Respuesta<VehiculoResponseDto>> ObtenerPorIdAsync(int id);
    Task<Respuesta<VehiculoResponseDto>> CrearAsync(VehiculoRequestDto dto);
    Task<Respuesta<VehiculoResponseDto>> ActualizarAsync(int id, VehiculoRequestDto dto);
    Task<Respuesta<bool>> EliminarAsync(int id);
}
