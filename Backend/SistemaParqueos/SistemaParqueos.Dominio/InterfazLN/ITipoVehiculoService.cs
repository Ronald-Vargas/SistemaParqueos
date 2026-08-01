using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN;

public interface ITipoVehiculoService
{
    Task<Respuesta<IEnumerable<TipoVehiculoResponseDto>>> ObtenerTodosAsync();
    Task<Respuesta<TipoVehiculoResponseDto>> ObtenerPorIdAsync(int id);
    Task<Respuesta<TipoVehiculoResponseDto>> CrearAsync(TipoVehiculoRequestDto dto);
    Task<Respuesta<TipoVehiculoResponseDto>> ActualizarAsync(int id, TipoVehiculoRequestDto dto);
    Task<Respuesta<bool>> EliminarAsync(int id);
}
