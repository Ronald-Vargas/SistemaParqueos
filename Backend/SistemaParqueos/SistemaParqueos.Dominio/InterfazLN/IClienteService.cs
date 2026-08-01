using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN;

public interface IClienteService
{
    Task<Respuesta<IEnumerable<ClienteResponseDto>>> ObtenerTodosAsync();
    Task<Respuesta<ClienteResponseDto>> ObtenerPorIdAsync(int id);
    Task<Respuesta<ClienteResponseDto>> CrearAsync(ClienteRequestDto dto);
    Task<Respuesta<ClienteResponseDto>> ActualizarAsync(int id, ClienteRequestDto dto);
    Task<Respuesta<bool>> EliminarAsync(int id);
}
