using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN;

public interface IParqueoService
{
    Task<Respuesta<IEnumerable<ParqueoResponseDto>>> ObtenerTodosAsync();
    Task<Respuesta<ParqueoResponseDto>> ObtenerPorIdAsync(int id);
    Task<Respuesta<ParqueoResponseDto>> CrearAsync(ParqueoRequestDto dto);
    Task<Respuesta<ParqueoResponseDto>> ActualizarAsync(int id, ParqueoRequestDto dto);
    Task<Respuesta<bool>> EliminarAsync(int id);
}
